using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models
{
    /// <summary>
    /// Represents a line item in an order
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Unique identifier for the order item
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderItemID { get; set; }

        /// <summary>
        /// Foreign key to the Order table
        /// </summary>
        [Required]
        public int OrderID { get; set; }

        /// <summary>
        /// Navigation property for the order
        /// </summary>
        [ForeignKey("OrderID")]
        public virtual Order Order { get; set; }

        /// <summary>
        /// Foreign key to the Product table
        /// </summary>
        [Required]
        public int ProductID { get; set; }

        /// <summary>
        /// Navigation property for the product
        /// </summary>
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }

        /// <summary>
        /// Quantity ordered
        /// </summary>
        [Required]
        public int Quantity { get; set; }

        /// <summary>
        /// Unit price at the time of order (may differ from current product price)
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Total price for this line item (Quantity * UnitPrice)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// Special preparation instructions for this item
        /// </summary>
        [StringLength(500)]
        public string SpecialInstructions { get; set; }

        /// <summary>
        /// Status of this item in the kitchen
        /// </summary>
        [StringLength(20)]
        public string Status { get; set; } // Ordered, Preparing, Ready, Served

        /// <summary>
        /// Course sequence (1 = Appetizer, 2 = Main, 3 = Dessert)
        /// </summary>
        public int? CourseSequence { get; set; }

        /// <summary>
        /// Time when the item was sent to kitchen
        /// </summary>
        public DateTime? SentToKitchenTime { get; set; }

        /// <summary>
        /// Time when the item was marked as ready
        /// </summary>
        public DateTime? ReadyTime { get; set; }

        /// <summary>
        /// Time when the item was served to customer
        /// </summary>
        public DateTime? ServedTime { get; set; }

        /// <summary>
        /// Discount applied to this specific item
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; }

        /// <summary>
        /// Indicates if this item has been voided
        /// </summary>
        public bool IsVoided { get; set; }

        /// <summary>
        /// Reason for voiding the item
        /// </summary>
        [StringLength(200)]
        public string VoidReason { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public OrderItem()
        {
            Status = "Ordered";
            Quantity = 1;
            IsVoided = false;
        }

        /// <summary>
        /// Calculates the total price based on quantity and unit price
        /// </summary>
        public void CalculateTotalPrice()
        {
            TotalPrice = (Quantity * UnitPrice) - DiscountAmount;

            if (TotalPrice < 0)
                TotalPrice = 0;
        }

        /// <summary>
        /// Marks the item as sent to kitchen
        /// </summary>
        public void SendToKitchen()
        {
            if (IsVoided)
                throw new InvalidOperationException("Cannot send voided item to kitchen");

            Status = "Preparing";
            SentToKitchenTime = DateTime.Now;
        }

        /// <summary>
        /// Marks the item as ready
        /// </summary>
        public void MarkAsReady()
        {
            if (Status != "Preparing")
                throw new InvalidOperationException("Item must be in Preparing status");

            Status = "Ready";
            ReadyTime = DateTime.Now;
        }

        /// <summary>
        /// Marks the item as served
        /// </summary>
        public void MarkAsServed()
        {
            if (Status != "Ready")
                throw new InvalidOperationException("Item must be in Ready status");

            Status = "Served";
            ServedTime = DateTime.Now;
        }

        /// <summary>
        /// Voids the item with a reason
        /// </summary>
        public void Void(string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Void reason is required");

            IsVoided = true;
            VoidReason = reason;
            Status = "Voided";
        }

        /// <summary>
        /// Applies a discount to the item
        /// </summary>
        public void ApplyDiscount(decimal discountAmount)
        {
            if (discountAmount < 0)
                throw new ArgumentException("Discount amount cannot be negative");

            if (discountAmount > (Quantity * UnitPrice))
                throw new ArgumentException("Discount cannot exceed item total");

            DiscountAmount = discountAmount;
            CalculateTotalPrice();
        }

        /// <summary>
        /// Gets the preparation time elapsed in minutes
        /// </summary>
        public int? GetPreparationTimeMinutes()
        {
            if (SentToKitchenTime == null)
                return null;

            var endTime = ReadyTime ?? DateTime.Now;
            return (int)(endTime - SentToKitchenTime.Value).TotalMinutes;
        }
    }
}
