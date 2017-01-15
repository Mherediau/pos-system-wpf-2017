using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using POSSystem.Data;
using POSSystem.Models;

namespace POSSystem.Services
{
    /// <summary>
    /// Business logic service for order management
    /// </summary>
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderItem> _orderItemRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Table> _tableRepository;

        /// <summary>
        /// Constructor with dependency injection
        /// </summary>
        public OrderService(
            IRepository<Order> orderRepository,
            IRepository<OrderItem> orderItemRepository,
            IRepository<Product> productRepository,
            IRepository<Table> tableRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _orderItemRepository = orderItemRepository ?? throw new ArgumentNullException(nameof(orderItemRepository));
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
            _tableRepository = tableRepository ?? throw new ArgumentNullException(nameof(tableRepository));
        }

        /// <summary>
        /// Creates a new order
        /// </summary>
        public async Task<Order> CreateOrderAsync(int tableNumber, int serverID, string orderType)
        {
            // Generate unique order number
            var orderNumber = await GenerateOrderNumberAsync();

            var order = new Order
            {
                OrderNumber = orderNumber,
                TableNumber = tableNumber,
                ServerID = serverID,
                OrderType = orderType,
                OrderDate = DateTime.Now,
                Status = "Pending",
                PaymentStatus = "Unpaid"
            };

            await _orderRepository.AddAsync(order);

            // Update table status
            var table = (await _tableRepository.FindAsync(t => t.TableNumber == tableNumber)).FirstOrDefault();
            if (table != null)
            {
                table.AssignOrder(order.OrderID);
                await _tableRepository.UpdateAsync(table);
            }

            return order;
        }

        /// <summary>
        /// Adds an item to an order
        /// </summary>
        public async Task<OrderItem> AddItemToOrderAsync(int orderID, int productID, int quantity, string specialInstructions = null)
        {
            // Validate order exists
            var order = await _orderRepository.GetByIdAsync(orderID);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            if (order.Status == "Cancelled" || order.Status == "Completed")
                throw new InvalidOperationException("Cannot modify completed or cancelled orders");

            // Validate product exists
            var product = await _productRepository.GetByIdAsync(productID);
            if (product == null)
                throw new InvalidOperationException("Product not found");

            if (!product.IsAvailable)
                throw new InvalidOperationException("Product is not available");

            // Create order item
            var orderItem = new OrderItem
            {
                OrderID = orderID,
                ProductID = productID,
                Quantity = quantity,
                UnitPrice = product.Price,
                SpecialInstructions = specialInstructions,
                Status = "Ordered"
            };

            orderItem.CalculateTotalPrice();

            await _orderItemRepository.AddAsync(orderItem);

            // Update order totals
            await RecalculateOrderTotalsAsync(orderID);

            return orderItem;
        }

        /// <summary>
        /// Removes an item from an order
        /// </summary>
        public async Task RemoveItemFromOrderAsync(int orderItemID)
        {
            var orderItem = await _orderItemRepository.GetByIdAsync(orderItemID);
            if (orderItem == null)
                throw new InvalidOperationException("Order item not found");

            var orderID = orderItem.OrderID;

            await _orderItemRepository.RemoveAsync(orderItem);

            // Update order totals
            await RecalculateOrderTotalsAsync(orderID);
        }

        /// <summary>
        /// Updates order item quantity
        /// </summary>
        public async Task UpdateOrderItemQuantityAsync(int orderItemID, int newQuantity)
        {
            if (newQuantity <= 0)
                throw new ArgumentException("Quantity must be positive");

            var orderItem = await _orderItemRepository.GetByIdAsync(orderItemID);
            if (orderItem == null)
                throw new InvalidOperationException("Order item not found");

            orderItem.Quantity = newQuantity;
            orderItem.CalculateTotalPrice();

            await _orderItemRepository.UpdateAsync(orderItem);

            // Update order totals
            await RecalculateOrderTotalsAsync(orderItem.OrderID);
        }

        /// <summary>
        /// Applies discount to order
        /// </summary>
        public async Task ApplyDiscountAsync(int orderID, decimal discountAmount)
        {
            var order = await _orderRepository.GetByIdAsync(orderID);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            order.ApplyDiscount(discountAmount);
            await _orderRepository.UpdateAsync(order);
        }

        /// <summary>
        /// Applies tip to order
        /// </summary>
        public async Task ApplyTipAsync(int orderID, decimal tipAmount)
        {
            var order = await _orderRepository.GetByIdAsync(orderID);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            order.TipAmount = tipAmount;
            order.CalculateTotals();

            await _orderRepository.UpdateAsync(order);
        }

        /// <summary>
        /// Completes an order
        /// </summary>
        public async Task CompleteOrderAsync(int orderID)
        {
            var order = await _orderRepository.GetByIdAsync(orderID);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            if (!order.CanComplete())
                throw new InvalidOperationException("Order cannot be completed");

            order.Status = "Completed";
            await _orderRepository.UpdateAsync(order);

            // Update table status
            if (order.TableNumber.HasValue)
            {
                var table = (await _tableRepository.FindAsync(t => t.TableNumber == order.TableNumber.Value)).FirstOrDefault();
                if (table != null)
                {
                    table.MarkForCleaning();
                    await _tableRepository.UpdateAsync(table);
                }
            }
        }

        /// <summary>
        /// Cancels an order
        /// </summary>
        public async Task CancelOrderAsync(int orderID)
        {
            var order = await _orderRepository.GetByIdAsync(orderID);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            order.Status = "Cancelled";
            await _orderRepository.UpdateAsync(order);
        }

        /// <summary>
        /// Gets order with all details
        /// </summary>
        public async Task<Order> GetOrderDetailsAsync(int orderID)
        {
            var orders = await _orderRepository.GetWithIncludeAsync(
                o => o.OrderID == orderID,
                o => o.OrderItems,
                o => o.Server,
                o => o.Customer,
                o => o.Payments);

            return orders.FirstOrDefault();
        }

        /// <summary>
        /// Gets active orders for a server
        /// </summary>
        public async Task<IEnumerable<Order>> GetServerActiveOrdersAsync(int serverID)
        {
            return await _orderRepository.FindAsync(
                o => o.ServerID == serverID &&
                     (o.Status == "Pending" || o.Status == "InProgress"));
        }

        /// <summary>
        /// Generates a unique order number
        /// </summary>
        private async Task<string> GenerateOrderNumberAsync()
        {
            var count = await _orderRepository.CountAsync();
            var orderNumber = $"ORD-{DateTime.Now:yyyyMMdd}-{(count + 1):D4}";
            return orderNumber;
        }

        /// <summary>
        /// Recalculates order totals based on items
        /// </summary>
        private async Task RecalculateOrderTotalsAsync(int orderID)
        {
            var order = await GetOrderDetailsAsync(orderID);
            if (order != null)
            {
                order.CalculateTotals();
                await _orderRepository.UpdateAsync(order);
            }
        }
    }

    /// <summary>
    /// Order service interface
    /// </summary>
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(int tableNumber, int serverID, string orderType);
        Task<OrderItem> AddItemToOrderAsync(int orderID, int productID, int quantity, string specialInstructions = null);
        Task RemoveItemFromOrderAsync(int orderItemID);
        Task UpdateOrderItemQuantityAsync(int orderItemID, int newQuantity);
        Task ApplyDiscountAsync(int orderID, decimal discountAmount);
        Task ApplyTipAsync(int orderID, decimal tipAmount);
        Task CompleteOrderAsync(int orderID);
        Task CancelOrderAsync(int orderID);
        Task<Order> GetOrderDetailsAsync(int orderID);
        Task<IEnumerable<Order>> GetServerActiveOrdersAsync(int serverID);
    }
}
