using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models
{
    /// <summary>
    /// Represents a product (menu item) in the restaurant POS system
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Unique identifier for the product
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductID { get; set; }

        /// <summary>
        /// Stock Keeping Unit - unique code for inventory tracking
        /// </summary>
        [Required]
        [StringLength(50)]
        public string SKU { get; set; }

        /// <summary>
        /// Product name displayed on menu
        /// </summary>
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        /// <summary>
        /// Detailed description of the product
        /// </summary>
        [StringLength(500)]
        public string Description { get; set; }

        /// <summary>
        /// Category of the product (Appetizers, Entrees, Desserts, Beverages, etc.)
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        /// <summary>
        /// Subcategory for more specific grouping
        /// </summary>
        [StringLength(50)]
        public string SubCategory { get; set; }

        /// <summary>
        /// Selling price of the product
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        /// <summary>
        /// Cost to make/acquire the product
        /// </summary>
        [Column(TypeName = "decimal(18,2)")]
        public decimal Cost { get; set; }

        /// <summary>
        /// Tax rate as a decimal (e.g., 0.08 for 8%)
        /// </summary>
        [Column(TypeName = "decimal(5,4)")]
        public decimal TaxRate { get; set; }

        /// <summary>
        /// Indicates if the product is currently available for sale
        /// </summary>
        public bool IsAvailable { get; set; }

        /// <summary>
        /// Indicates if the product is active in the system
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// URL or path to the product image
        /// </summary>
        [StringLength(500)]
        public string ImageUrl { get; set; }

        /// <summary>
        /// Current stock quantity
        /// </summary>
        public int StockQuantity { get; set; }

        /// <summary>
        /// Minimum stock level before reorder alert
        /// </summary>
        public int MinStockLevel { get; set; }

        /// <summary>
        /// Unit of measurement (each, lb, oz, serving, etc.)
        /// </summary>
        [StringLength(20)]
        public string Unit { get; set; }

        /// <summary>
        /// Preparation time in minutes
        /// </summary>
        public int? PrepTimeMinutes { get; set; }

        /// <summary>
        /// Calorie count for nutritional information
        /// </summary>
        public int? Calories { get; set; }

        /// <summary>
        /// Allergen information (comma-separated)
        /// </summary>
        [StringLength(200)]
        public string Allergens { get; set; }

        /// <summary>
        /// Indicates if product is suitable for vegetarians
        /// </summary>
        public bool IsVegetarian { get; set; }

        /// <summary>
        /// Indicates if product is suitable for vegans
        /// </summary>
        public bool IsVegan { get; set; }

        /// <summary>
        /// Indicates if product is gluten-free
        /// </summary>
        public bool IsGlutenFree { get; set; }

        /// <summary>
        /// Display order for menu sorting
        /// </summary>
        public int SortOrder { get; set; }

        /// <summary>
        /// Date when product was added to the system
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Date when product was last modified
        /// </summary>
        public DateTime? ModifiedDate { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public Product()
        {
            CreatedDate = DateTime.Now;
            IsActive = true;
            IsAvailable = true;
            TaxRate = 0.08m; // Default 8% tax
            Unit = "each";
        }

        /// <summary>
        /// Checks if the product is in stock
        /// </summary>
        public bool IsInStock()
        {
            return StockQuantity > 0;
        }

        /// <summary>
        /// Checks if the product needs reordering
        /// </summary>
        public bool NeedsReorder()
        {
            return StockQuantity <= MinStockLevel;
        }

        /// <summary>
        /// Calculates the profit margin
        /// </summary>
        public decimal GetProfitMargin()
        {
            if (Price == 0)
                return 0;

            return ((Price - Cost) / Price) * 100;
        }

        /// <summary>
        /// Updates the stock quantity
        /// </summary>
        public void UpdateStock(int quantity)
        {
            StockQuantity += quantity;

            if (StockQuantity < 0)
                StockQuantity = 0;

            IsAvailable = StockQuantity > 0;
        }

        /// <summary>
        /// Validates the product data
        /// </summary>
        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                return false;

            if (string.IsNullOrWhiteSpace(SKU))
                return false;

            if (Price < 0)
                return false;

            if (Cost < 0)
                return false;

            if (TaxRate < 0 || TaxRate > 1)
                return false;

            return true;
        }
    }
}
