using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace POSSystem.Models
{
    /// <summary>
    /// Represents a customer order in the restaurant POS system
    /// </summary>
    public class Order
    {
        /// <summary>
        /// Unique identifier for the order
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderID { get; set; }

        /// <summary>
        /// Order number displayed to customers (e.g., "ORD-001")
        /// </summary>
        [Required]
        [StringLength(20)]
        public string OrderNumber { get; set; }

        /// <summary>
        /// Table number where the order originated
        /// </summary>
        public int? TableNumber { get; set; }

        /// <summary>
        /// Foreign key to the Employee table (server/waiter)
        /// </summary>
        public int ServerID { get; set; }

        /// <summary>
        /// Navigation property for the server
        /// </summary>
        [ForeignKey("ServerID")]
        public virtual Employee Server { get; set; }

        /// <summary>
        /// Date and time when the order was placed
        /// </summary>
        [Required]
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// Current status of the order
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Status { get; set; } // Pending, InProgress, Completed, Cancelled

        /// <summary>
        /// Subtotal amount before tax and tip
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        /// <summary>
        /// Tax amount calculated based on items
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TaxAmount { get; set; }

        /// <summary>
        /// Tip amount (can be percentage or fixed)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TipAmount { get; set; }

        /// <summary>
        /// Discount amount applied to the order
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Total amount including tax and tip
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Payment status of the order
        /// </summary>
        [Required]
        [StringLength(20)]
        public string PaymentStatus { get; set; } // Unpaid, Paid, PartiallyPaid, Refunded

        /// <summary>
        /// Optional customer ID for loyalty tracking
        /// </summary>
        public int? CustomerID { get; set; }

        /// <summary>
        /// Navigation property for the customer
        /// </summary>
        [ForeignKey("CustomerID")]
        public virtual Customer Customer { get; set; }

        /// <summary>
        /// Special instructions or notes for the order
        /// </summary>
        [StringLength(500)]
        public string Notes { get; set; }

        /// <summary>
        /// Indicates if the order is for dine-in, takeout, or delivery
        /// </summary>
        [Required]
        [StringLength(20)]
        public string OrderType { get; set; } // DineIn, Takeout, Delivery

        /// <summary>
        /// Indicates if the order is active
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Collection of order items
        /// </summary>
        public virtual ICollection<OrderItem> OrderItems { get; set; }

        /// <summary>
        /// Collection of payments for this order
        /// </summary>
        public virtual ICollection<Payment> Payments { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public Order()
        {
            OrderItems = new HashSet<OrderItem>();
            Payments = new HashSet<Payment>();
            OrderDate = DateTime.Now;
            Status = "Pending";
            PaymentStatus = "Unpaid";
            OrderType = "DineIn";
            IsActive = true;
        }

        /// <summary>
        /// Calculates the order totals based on items
        /// </summary>
        public void CalculateTotals()
        {
            if (OrderItems == null || !OrderItems.Any())
            {
                Subtotal = 0;
                TaxAmount = 0;
                TotalAmount = 0;
                return;
            }

            // Calculate subtotal
            Subtotal = OrderItems.Sum(item => item.TotalPrice);

            // Calculate tax (assuming tax rate is on product)
            TaxAmount = OrderItems.Sum(item => item.Quantity * item.UnitPrice * (item.Product?.TaxRate ?? 0));

            // Calculate total
            TotalAmount = Subtotal + TaxAmount + TipAmount - DiscountAmount;
        }

        /// <summary>
        /// Adds an item to the order
        /// </summary>
        public void AddItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            item.OrderID = this.OrderID;
            OrderItems.Add(item);
            CalculateTotals();
        }

        /// <summary>
        /// Removes an item from the order
        /// </summary>
        public void RemoveItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            OrderItems.Remove(item);
            CalculateTotals();
        }

        /// <summary>
        /// Applies a discount to the order
        /// </summary>
        public void ApplyDiscount(decimal discountAmount)
        {
            if (discountAmount < 0)
                throw new ArgumentException("Discount amount cannot be negative");

            DiscountAmount = discountAmount;
            CalculateTotals();
        }

        /// <summary>
        /// Validates if the order can be completed
        /// </summary>
        public bool CanComplete()
        {
            return OrderItems != null && OrderItems.Any() && Status != "Cancelled";
        }
    }
}
