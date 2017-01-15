using System;
using System.Threading.Tasks;
using POSSystem.Data;
using POSSystem.Models;
using Stripe;

namespace POSSystem.Services
{
    /// <summary>
    /// Payment processing service using Stripe
    /// </summary>
    public class PaymentService : IPaymentService
    {
        private readonly IRepository<Payment> _paymentRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly string _stripeApiKey;

        /// <summary>
        /// Constructor
        /// </summary>
        public PaymentService(
            IRepository<Payment> paymentRepository,
            IRepository<Order> orderRepository,
            IRepository<Customer> customerRepository,
            string stripeApiKey)
        {
            _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
            _stripeApiKey = stripeApiKey ?? throw new ArgumentNullException(nameof(stripeApiKey));

            // Configure Stripe
            StripeConfiguration.ApiKey = _stripeApiKey;
        }

        /// <summary>
        /// Processes a cash payment
        /// </summary>
        public async Task<Payment> ProcessCashPaymentAsync(int orderID, decimal tenderedAmount, decimal tipAmount = 0)
        {
            var order = await _orderRepository.GetByIdAsync(orderID);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            var totalDue = order.TotalAmount + tipAmount;

            if (tenderedAmount < totalDue)
                throw new InvalidOperationException("Tendered amount is less than total due");

            var payment = new Payment
            {
                OrderID = orderID,
                PaymentMethod = "Cash",
                Amount = totalDue,
                TipAmount = tipAmount,
                Status = "Pending"
            };

            payment.ProcessCashPayment(tenderedAmount);

            await _paymentRepository.AddAsync(payment);

            // Update order payment status
            await UpdateOrderPaymentStatusAsync(orderID);

            // Update customer loyalty if applicable
            if (order.CustomerID.HasValue)
            {
                await UpdateCustomerLoyaltyAsync(order.CustomerID.Value, order.TotalAmount);
            }

            return payment;
        }

        /// <summary>
        /// Processes a credit/debit card payment using Stripe
        /// </summary>
        public async Task<Payment> ProcessCardPaymentAsync(int orderID, string cardToken, decimal tipAmount = 0)
        {
            var order = await _orderRepository.GetByIdAsync(orderID);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            var totalAmount = order.TotalAmount + tipAmount;

            var payment = new Payment
            {
                OrderID = orderID,
                PaymentMethod = "CreditCard",
                Amount = totalAmount,
                TipAmount = tipAmount,
                Status = "Pending"
            };

            try
            {
                // Create Stripe charge
                var chargeOptions = new ChargeCreateOptions
                {
                    Amount = (long)(totalAmount * 100), // Convert to cents
                    Currency = "usd",
                    Description = $"Order {order.OrderNumber}",
                    Source = cardToken,
                    Metadata = new System.Collections.Generic.Dictionary<string, string>
                    {
                        { "OrderID", orderID.ToString() },
                        { "OrderNumber", order.OrderNumber }
                    }
                };

                var chargeService = new ChargeService();
                var charge = await chargeService.CreateAsync(chargeOptions);

                // Process successful payment
                payment.ProcessCardPayment(
                    charge.Id,
                    charge.AuthorizationCode,
                    charge.Source.Card.Last4,
                    charge.Source.Card.Brand);

                await _paymentRepository.AddAsync(payment);

                // Update order payment status
                await UpdateOrderPaymentStatusAsync(orderID);

                // Update customer loyalty
                if (order.CustomerID.HasValue)
                {
                    await UpdateCustomerLoyaltyAsync(order.CustomerID.Value, order.TotalAmount);
                }
            }
            catch (StripeException ex)
            {
                payment.Decline(ex.Message);
                await _paymentRepository.AddAsync(payment);
                throw new InvalidOperationException($"Payment failed: {ex.Message}");
            }

            return payment;
        }

        /// <summary>
        /// Processes a split payment (multiple payment methods)
        /// </summary>
        public async Task<Payment[]> ProcessSplitPaymentAsync(int orderID, decimal cashAmount, string cardToken, decimal tipAmount = 0)
        {
            var order = await _orderRepository.GetByIdAsync(orderID);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            var totalDue = order.TotalAmount + tipAmount;

            if (cashAmount + (totalDue - cashAmount) != totalDue)
                throw new ArgumentException("Split amounts do not match total");

            // Process cash portion
            var cashPayment = await ProcessCashPaymentAsync(orderID, cashAmount, 0);

            // Process card portion
            var cardAmount = totalDue - cashAmount;
            var cardPayment = await ProcessCardPaymentAsync(orderID, cardToken, tipAmount);

            return new[] { cashPayment, cardPayment };
        }

        /// <summary>
        /// Processes a refund
        /// </summary>
        public async Task<Payment> ProcessRefundAsync(int paymentID, decimal refundAmount, string reason)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentID);
            if (payment == null)
                throw new InvalidOperationException("Payment not found");

            if (payment.PaymentMethod == "CreditCard" || payment.PaymentMethod == "DebitCard")
            {
                try
                {
                    // Process Stripe refund
                    var refundOptions = new RefundCreateOptions
                    {
                        Charge = payment.TransactionID,
                        Amount = (long)(refundAmount * 100) // Convert to cents
                    };

                    var refundService = new RefundService();
                    var refund = await refundService.CreateAsync(refundOptions);

                    payment.ProcessRefund(refundAmount, reason);
                }
                catch (StripeException ex)
                {
                    throw new InvalidOperationException($"Refund failed: {ex.Message}");
                }
            }
            else
            {
                // Cash refund
                payment.ProcessRefund(refundAmount, reason);
            }

            await _paymentRepository.UpdateAsync(payment);

            // Update order payment status
            await UpdateOrderPaymentStatusAsync(payment.OrderID);

            return payment;
        }

        /// <summary>
        /// Gets payment details
        /// </summary>
        public async Task<Payment> GetPaymentDetailsAsync(int paymentID)
        {
            return await _paymentRepository.GetByIdAsync(paymentID);
        }

        /// <summary>
        /// Updates order payment status based on payments received
        /// </summary>
        private async Task UpdateOrderPaymentStatusAsync(int orderID)
        {
            var order = await _orderRepository.GetByIdAsync(orderID);
            if (order == null)
                return;

            var payments = await _paymentRepository.FindAsync(p => p.OrderID == orderID && p.Status == "Approved");

            decimal totalPaid = 0;
            foreach (var payment in payments)
            {
                totalPaid += payment.Amount;
            }

            if (totalPaid >= order.TotalAmount)
            {
                order.PaymentStatus = "Paid";
            }
            else if (totalPaid > 0)
            {
                order.PaymentStatus = "PartiallyPaid";
            }
            else
            {
                order.PaymentStatus = "Unpaid";
            }

            await _orderRepository.UpdateAsync(order);
        }

        /// <summary>
        /// Updates customer loyalty points after purchase
        /// </summary>
        private async Task UpdateCustomerLoyaltyAsync(int customerID, decimal purchaseAmount)
        {
            var customer = await _customerRepository.GetByIdAsync(customerID);
            if (customer != null)
            {
                customer.RecordPurchase(purchaseAmount);
                await _customerRepository.UpdateAsync(customer);
            }
        }
    }

    /// <summary>
    /// Payment service interface
    /// </summary>
    public interface IPaymentService
    {
        Task<Payment> ProcessCashPaymentAsync(int orderID, decimal tenderedAmount, decimal tipAmount = 0);
        Task<Payment> ProcessCardPaymentAsync(int orderID, string cardToken, decimal tipAmount = 0);
        Task<Payment[]> ProcessSplitPaymentAsync(int orderID, decimal cashAmount, string cardToken, decimal tipAmount = 0);
        Task<Payment> ProcessRefundAsync(int paymentID, decimal refundAmount, string reason);
        Task<Payment> GetPaymentDetailsAsync(int paymentID);
    }
}
