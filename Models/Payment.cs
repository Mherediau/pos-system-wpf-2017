using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models
{
    /// <summary>
    /// Represents a payment transaction for an order
    /// </summary>
    public class Payment
    {
        /// <summary>
        /// Unique identifier for the payment
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PaymentID { get; set; }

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
        /// Payment method used
        /// </summary>
        [Required]
        [StringLength(20)]
        public string PaymentMethod { get; set; } // Cash, CreditCard, DebitCard, MobilePayment, GiftCard

        /// <summary>
        /// Amount paid in this transaction
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        /// <summary>
        /// Transaction ID from payment processor (for card payments)
        /// </summary>
        [StringLength(100)]
        public string TransactionID { get; set; }

        /// <summary>
        /// Authorization code from payment processor
        /// </summary>
        [StringLength(50)]
        public string AuthorizationCode { get; set; }

        /// <summary>
        /// Last 4 digits of card number (for reference)
        /// </summary>
        [StringLength(4)]
        public string CardLastFour { get; set; }

        /// <summary>
        /// Card type (Visa, MasterCard, Amex, etc.)
        /// </summary>
        [StringLength(20)]
        public string CardType { get; set; }

        /// <summary>
        /// Date and time when payment was processed
        /// </summary>
        [Required]
        public DateTime ProcessedDate { get; set; }

        /// <summary>
        /// Status of the payment
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Status { get; set; } // Pending, Approved, Declined, Refunded, Voided

        /// <summary>
        /// Currency code (USD, EUR, etc.)
        /// </summary>
        [StringLength(3)]
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Amount tendered by customer (for cash payments)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? TenderedAmount { get; set; }

        /// <summary>
        /// Change given to customer (for cash payments)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? ChangeAmount { get; set; }

        /// <summary>
        /// Tip amount included in this payment
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TipAmount { get; set; }

        /// <summary>
        /// Reference number for the payment
        /// </summary>
        [StringLength(50)]
        public string ReferenceNumber { get; set; }

        /// <summary>
        /// Notes about the payment
        /// </summary>
        [StringLength(500)]
        public string Notes { get; set; }

        /// <summary>
        /// Employee who processed the payment
        /// </summary>
        public int? ProcessedByEmployeeID { get; set; }

        /// <summary>
        /// Refund amount (if payment was refunded)
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal? RefundAmount { get; set; }

        /// <summary>
        /// Date when refund was processed
        /// </summary>
        public DateTime? RefundDate { get; set; }

        /// <summary>
        /// Reason for refund
        /// </summary>
        [StringLength(200)]
        public string RefundReason { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public Payment()
        {
            ProcessedDate = DateTime.Now;
            Status = "Pending";
            CurrencyCode = "USD";
            TipAmount = 0;
        }

        /// <summary>
        /// Processes a cash payment
        /// </summary>
        public void ProcessCashPayment(decimal tenderedAmount)
        {
            if (tenderedAmount < Amount)
                throw new InvalidOperationException("Tendered amount is less than payment amount");

            PaymentMethod = "Cash";
            TenderedAmount = tenderedAmount;
            ChangeAmount = tenderedAmount - Amount;
            Status = "Approved";
            ProcessedDate = DateTime.Now;
        }

        /// <summary>
        /// Processes a card payment with Stripe
        /// </summary>
        public void ProcessCardPayment(string transactionId, string authCode, string cardLastFour, string cardType)
        {
            if (string.IsNullOrWhiteSpace(transactionId))
                throw new ArgumentException("Transaction ID is required");

            TransactionID = transactionId;
            AuthorizationCode = authCode;
            CardLastFour = cardLastFour;
            CardType = cardType;
            Status = "Approved";
            ProcessedDate = DateTime.Now;
        }

        /// <summary>
        /// Declines the payment
        /// </summary>
        public void Decline(string reason)
        {
            Status = "Declined";
            Notes = reason;
            ProcessedDate = DateTime.Now;
        }

        /// <summary>
        /// Processes a refund
        /// </summary>
        public void ProcessRefund(decimal refundAmount, string reason)
        {
            if (Status != "Approved")
                throw new InvalidOperationException("Only approved payments can be refunded");

            if (refundAmount > Amount)
                throw new ArgumentException("Refund amount cannot exceed payment amount");

            RefundAmount = refundAmount;
            RefundDate = DateTime.Now;
            RefundReason = reason;
            Status = "Refunded";
        }

        /// <summary>
        /// Voids the payment
        /// </summary>
        public void Void(string reason)
        {
            if (Status == "Refunded")
                throw new InvalidOperationException("Refunded payments cannot be voided");

            Status = "Voided";
            Notes = reason;
        }

        /// <summary>
        /// Checks if payment is successful
        /// </summary>
        public bool IsSuccessful()
        {
            return Status == "Approved";
        }
    }
}
