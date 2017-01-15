using System;
using System.Data.Entity;
using POSSystem.Models;

namespace POSSystem.Data
{
    /// <summary>
    /// Entity Framework DbContext for the POS System
    /// </summary>
    public class POSContext : DbContext
    {
        /// <summary>
        /// Constructor - uses connection string from App.config
        /// </summary>
        public POSContext() : base("name=POSConnection")
        {
            // Enable lazy loading
            this.Configuration.LazyLoadingEnabled = true;

            // Enable proxy creation for navigation properties
            this.Configuration.ProxyCreationEnabled = true;

            // Disable automatic migrations
            Database.SetInitializer<POSContext>(null);
        }

        /// <summary>
        /// Products (menu items) table
        /// </summary>
        public DbSet<Product> Products { get; set; }

        /// <summary>
        /// Orders table
        /// </summary>
        public DbSet<Order> Orders { get; set; }

        /// <summary>
        /// Order items (line items) table
        /// </summary>
        public DbSet<OrderItem> OrderItems { get; set; }

        /// <summary>
        /// Employees table
        /// </summary>
        public DbSet<Employee> Employees { get; set; }

        /// <summary>
        /// Customers table
        /// </summary>
        public DbSet<Customer> Customers { get; set; }

        /// <summary>
        /// Payments table
        /// </summary>
        public DbSet<Payment> Payments { get; set; }

        /// <summary>
        /// Tables (restaurant tables) table
        /// </summary>
        public DbSet<Table> Tables { get; set; }

        /// <summary>
        /// Configures entity relationships and constraints
        /// </summary>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Order -> OrderItems relationship (one-to-many)
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithRequired(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderID)
                .WillCascadeOnDelete(false);

            // Configure Order -> Payments relationship (one-to-many)
            modelBuilder.Entity<Order>()
                .HasMany(o => o.Payments)
                .WithRequired(p => p.Order)
                .HasForeignKey(p => p.OrderID)
                .WillCascadeOnDelete(false);

            // Configure Order -> Employee (Server) relationship
            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Server)
                .WithMany(e => e.Orders)
                .HasForeignKey(o => o.ServerID)
                .WillCascadeOnDelete(false);

            // Configure Order -> Customer relationship (optional)
            modelBuilder.Entity<Order>()
                .HasOptional(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerID)
                .WillCascadeOnDelete(false);

            // Configure OrderItem -> Product relationship
            modelBuilder.Entity<OrderItem>()
                .HasRequired(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductID)
                .WillCascadeOnDelete(false);

            // Configure Table -> Employee (AssignedServer) relationship
            modelBuilder.Entity<Table>()
                .HasOptional(t => t.AssignedServer)
                .WithMany()
                .HasForeignKey(t => t.AssignedServerID)
                .WillCascadeOnDelete(false);

            // Configure decimal precision for financial fields
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.Cost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.Subtotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TaxAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TipAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            // Configure unique constraints
            modelBuilder.Entity<Product>()
                .HasIndex(p => p.SKU)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Username)
                .IsUnique();

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // Configure table names (optional - by convention they use plural)
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<Order>().ToTable("Orders");
            modelBuilder.Entity<OrderItem>().ToTable("OrderItems");
            modelBuilder.Entity<Employee>().ToTable("Employees");
            modelBuilder.Entity<Customer>().ToTable("Customers");
            modelBuilder.Entity<Payment>().ToTable("Payments");
            modelBuilder.Entity<Table>().ToTable("Tables");
        }

        /// <summary>
        /// Override SaveChanges to add audit trail
        /// </summary>
        public override int SaveChanges()
        {
            // Update timestamp fields before saving
            var entries = ChangeTracker.Entries();

            foreach (var entry in entries)
            {
                if (entry.Entity is Product product)
                {
                    if (entry.State == EntityState.Added)
                    {
                        product.CreatedDate = DateTime.Now;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        product.ModifiedDate = DateTime.Now;
                    }
                }
            }

            return base.SaveChanges();
        }
    }
}
