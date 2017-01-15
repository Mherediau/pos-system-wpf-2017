using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSSystem.Models
{
    /// <summary>
    /// Represents a restaurant table
    /// </summary>
    public class Table
    {
        /// <summary>
        /// Unique identifier for the table
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TableID { get; set; }

        /// <summary>
        /// Table number displayed to staff and customers
        /// </summary>
        [Required]
        public int TableNumber { get; set; }

        /// <summary>
        /// Maximum seating capacity
        /// </summary>
        [Required]
        public int Capacity { get; set; }

        /// <summary>
        /// Current status of the table
        /// </summary>
        [Required]
        [StringLength(20)]
        public string Status { get; set; } // Available, Occupied, Reserved, Cleaning

        /// <summary>
        /// Location zone or section (Patio, Indoor, Bar, etc.)
        /// </summary>
        [StringLength(50)]
        public string LocationZone { get; set; }

        /// <summary>
        /// Currently assigned server ID
        /// </summary>
        public int? AssignedServerID { get; set; }

        /// <summary>
        /// Navigation property for assigned server
        /// </summary>
        [ForeignKey("AssignedServerID")]
        public virtual Employee AssignedServer { get; set; }

        /// <summary>
        /// Currently active order ID for this table
        /// </summary>
        public int? CurrentOrderID { get; set; }

        /// <summary>
        /// Time when table was occupied
        /// </summary>
        public DateTime? OccupiedTime { get; set; }

        /// <summary>
        /// Number of guests currently seated
        /// </summary>
        public int? CurrentGuestCount { get; set; }

        /// <summary>
        /// Table shape (Square, Round, Rectangle)
        /// </summary>
        [StringLength(20)]
        public string Shape { get; set; }

        /// <summary>
        /// X coordinate for visual layout
        /// </summary>
        public int? LayoutX { get; set; }

        /// <summary>
        /// Y coordinate for visual layout
        /// </summary>
        public int? LayoutY { get; set; }

        /// <summary>
        /// Width for visual layout
        /// </summary>
        public int? LayoutWidth { get; set; }

        /// <summary>
        /// Height for visual layout
        /// </summary>
        public int? LayoutHeight { get; set; }

        /// <summary>
        /// Indicates if table is active/in use
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Special notes about the table
        /// </summary>
        [StringLength(200)]
        public string Notes { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        public Table()
        {
            Status = "Available";
            IsActive = true;
            Shape = "Square";
        }

        /// <summary>
        /// Occupies the table with guests
        /// </summary>
        public void Occupy(int guestCount, int serverID)
        {
            if (Status != "Available")
                throw new InvalidOperationException("Table is not available");

            if (guestCount > Capacity)
                throw new ArgumentException("Guest count exceeds table capacity");

            Status = "Occupied";
            CurrentGuestCount = guestCount;
            AssignedServerID = serverID;
            OccupiedTime = DateTime.Now;
        }

        /// <summary>
        /// Reserves the table
        /// </summary>
        public void Reserve()
        {
            if (Status == "Occupied")
                throw new InvalidOperationException("Cannot reserve occupied table");

            Status = "Reserved";
        }

        /// <summary>
        /// Marks table as needing cleaning
        /// </summary>
        public void MarkForCleaning()
        {
            Status = "Cleaning";
            CurrentGuestCount = null;
            AssignedServerID = null;
            CurrentOrderID = null;
            OccupiedTime = null;
        }

        /// <summary>
        /// Makes table available
        /// </summary>
        public void MakeAvailable()
        {
            Status = "Available";
            CurrentGuestCount = null;
            AssignedServerID = null;
            CurrentOrderID = null;
            OccupiedTime = null;
        }

        /// <summary>
        /// Gets how long the table has been occupied (in minutes)
        /// </summary>
        public int? GetOccupiedDuration()
        {
            if (OccupiedTime == null)
                return null;

            return (int)(DateTime.Now - OccupiedTime.Value).TotalMinutes;
        }

        /// <summary>
        /// Assigns an order to the table
        /// </summary>
        public void AssignOrder(int orderID)
        {
            if (Status != "Occupied")
                throw new InvalidOperationException("Can only assign orders to occupied tables");

            CurrentOrderID = orderID;
        }

        /// <summary>
        /// Checks if table is available
        /// </summary>
        public bool IsAvailable()
        {
            return Status == "Available" && IsActive;
        }
    }
}
