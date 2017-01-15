using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models
{
    /// <summary>
    /// Represents a customer in the restaurant loyalty program
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Unique identifier for the customer
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerID { get; set; }

        /// <summary>
        /// Customer's full name
        /// </summary>
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        /// <summary>
        /// Customer's first name
        /// </summary>
        [StringLength(50)]
        public string FirstName { get; set; }

        /// <summary>
        /// Customer's last name
        /// </summary>
        [StringLength(50)]
        public string LastName { get; set; }

        /// <summary>
        /// Customer's email address
        /// </summary>
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        /// <summary>
        /// Customer's phone number
        /// </summary>
        [StringLength(20)]
        public string Phone { get; set; }

        /// <summary>
        /// Customer's date of birth (for birthday promotions)
        /// </summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>
        /// Loyalty points accumulated
        /// </summary>
        public int LoyaltyPoints { get; set; }

        /// <summary>
        /// Total amount spent by customer
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalSpent { get; set; }

        /// <summary>
        /// Number of visits
        /// </summary>
        public int VisitCount { get; set; }

        /// <summary>
        /// Date when customer joined loyalty program
        /// </summary>
        [Required]
        public DateTime JoinDate { get; set; }

        /// <summary>
        /// Date of last visit
        /// </summary>
        public DateTime? LastVisitDate { get; set; }

        /// <summary>
        /// Customer tier (Regular, Silver, Gold, Platinum)
        /// </summary>
        [StringLength(20)]
        public string Tier { get; set; }

        /// <summary>
        /// Preferred contact method
        /// </summary>
        [StringLength(20)]
        public string PreferredContactMethod { get; set; } // Email, SMS, Phone

        /// <summary>
        /// Opt-in for marketing communications
        /// </summary>
        public bool MarketingOptIn { get; set; }

        /// <summary>
        /// Notes about the customer
        /// </summary>
        [StringLength(500)]
        public string Notes { get; set; }

        /// <summary>
        /// Indicates if customer is active
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Navigation property for customer's orders
        /// </summary>
        public virtual ICollection<Order> Orders { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public Customer()
        {
            Orders = new HashSet<Order>();
            JoinDate = DateTime.Now;
            IsActive = true;
            LoyaltyPoints = 0;
            TotalSpent = 0;
            VisitCount = 0;
            Tier = "Regular";
            MarketingOptIn = false;
        }

        /// <summary>
        /// Adds loyalty points
        /// </summary>
        public void AddLoyaltyPoints(int points)
        {
            if (points < 0)
                throw new ArgumentException("Points cannot be negative");

            LoyaltyPoints += points;
            UpdateTier();
        }

        /// <summary>
        /// Redeems loyalty points
        /// </summary>
        public bool RedeemLoyaltyPoints(int points)
        {
            if (points < 0)
                throw new ArgumentException("Points cannot be negative");

            if (points > LoyaltyPoints)
                return false;

            LoyaltyPoints -= points;
            UpdateTier();
            return true;
        }

        /// <summary>
        /// Records a purchase
        /// </summary>
        public void RecordPurchase(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Amount cannot be negative");

            TotalSpent += amount;
            VisitCount++;
            LastVisitDate = DateTime.Now;

            // Award 1 point per dollar spent
            int pointsEarned = (int)Math.Floor(amount);
            AddLoyaltyPoints(pointsEarned);
        }

        /// <summary>
        /// Updates customer tier based on total spent
        /// </summary>
        private void UpdateTier()
        {
            if (TotalSpent >= 5000)
                Tier = "Platinum";
            else if (TotalSpent >= 2000)
                Tier = "Gold";
            else if (TotalSpent >= 500)
                Tier = "Silver";
            else
                Tier = "Regular";
        }

        /// <summary>
        /// Gets discount percentage based on tier
        /// </summary>
        public decimal GetTierDiscount()
        {
            switch (Tier)
            {
                case "Platinum":
                    return 0.15m; // 15%
                case "Gold":
                    return 0.10m; // 10%
                case "Silver":
                    return 0.05m; // 5%
                default:
                    return 0m;
            }
        }

        /// <summary>
        /// Checks if it's customer's birthday month
        /// </summary>
        public bool IsBirthdayMonth()
        {
            if (DateOfBirth == null)
                return false;

            return DateOfBirth.Value.Month == DateTime.Now.Month;
        }

        /// <summary>
        /// Gets customer's full display name
        /// </summary>
        public string GetDisplayName()
        {
            if (!string.IsNullOrWhiteSpace(FirstName) && !string.IsNullOrWhiteSpace(LastName))
                return $"{FirstName} {LastName}";

            return FullName;
        }
    }
}
