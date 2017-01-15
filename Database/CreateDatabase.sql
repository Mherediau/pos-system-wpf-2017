-- =============================================
-- Restaurant POS Database Schema
-- SQL Server 2014+
-- =============================================

USE master;
GO

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'RestaurantPOS')
BEGIN
    CREATE DATABASE RestaurantPOS;
END
GO

USE RestaurantPOS;
GO

-- =============================================
-- Table: Products (Menu Items)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE Products (
        ProductID INT PRIMARY KEY IDENTITY(1,1),
        SKU VARCHAR(50) UNIQUE NOT NULL,
        Name NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500),
        Category NVARCHAR(50) NOT NULL,
        SubCategory NVARCHAR(50),
        Price DECIMAL(18,2) NOT NULL CHECK (Price >= 0),
        Cost DECIMAL(18,2) CHECK (Cost >= 0),
        TaxRate DECIMAL(5,4) DEFAULT 0.08,
        IsAvailable BIT DEFAULT 1,
        IsActive BIT DEFAULT 1,
        ImageUrl NVARCHAR(500),
        StockQuantity INT DEFAULT 0,
        MinStockLevel INT DEFAULT 5,
        Unit NVARCHAR(20) DEFAULT 'each',
        PrepTimeMinutes INT,
        Calories INT,
        Allergens NVARCHAR(200),
        IsVegetarian BIT DEFAULT 0,
        IsVegan BIT DEFAULT 0,
        IsGlutenFree BIT DEFAULT 0,
        SortOrder INT DEFAULT 0,
        CreatedDate DATETIME DEFAULT GETDATE(),
        ModifiedDate DATETIME
    );

    CREATE INDEX IX_Products_SKU ON Products(SKU);
    CREATE INDEX IX_Products_Category ON Products(Category);
    CREATE INDEX IX_Products_IsAvailable ON Products(IsAvailable);
END
GO

-- =============================================
-- Table: Employees
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Employees]') AND type in (N'U'))
BEGIN
    CREATE TABLE Employees (
        EmployeeID INT PRIMARY KEY IDENTITY(1,1),
        Username VARCHAR(50) UNIQUE NOT NULL,
        PasswordHash VARCHAR(256) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL,
        Email VARCHAR(100),
        Phone VARCHAR(20),
        Role VARCHAR(20) NOT NULL CHECK (Role IN ('Manager', 'Server', 'Host', 'Kitchen', 'Bartender')),
        IsActive BIT DEFAULT 1,
        HireDate DATE NOT NULL,
        TerminationDate DATE,
        HourlyWage DECIMAL(18,2),
        PIN VARCHAR(10),
        LastLogin DATETIME,
        TotalTipsEarned DECIMAL(18,2) DEFAULT 0,
        TotalSales DECIMAL(18,2) DEFAULT 0,
        CommissionRate DECIMAL(5,4) DEFAULT 0,
        PhotoUrl NVARCHAR(500),
        Notes NVARCHAR(500),
        CreatedDate DATETIME DEFAULT GETDATE()
    );

    CREATE INDEX IX_Employees_Username ON Employees(Username);
    CREATE INDEX IX_Employees_Role ON Employees(Role);
END
GO

-- =============================================
-- Table: Customers
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Customers]') AND type in (N'U'))
BEGIN
    CREATE TABLE Customers (
        CustomerID INT PRIMARY KEY IDENTITY(1,1),
        FullName NVARCHAR(100) NOT NULL,
        FirstName NVARCHAR(50),
        LastName NVARCHAR(50),
        Email VARCHAR(100),
        Phone VARCHAR(20),
        DateOfBirth DATE,
        LoyaltyPoints INT DEFAULT 0,
        TotalSpent DECIMAL(18,2) DEFAULT 0,
        VisitCount INT DEFAULT 0,
        JoinDate DATE NOT NULL,
        LastVisitDate DATE,
        Tier VARCHAR(20) DEFAULT 'Regular',
        PreferredContactMethod VARCHAR(20),
        MarketingOptIn BIT DEFAULT 0,
        Notes NVARCHAR(500),
        IsActive BIT DEFAULT 1
    );

    CREATE INDEX IX_Customers_Email ON Customers(Email);
    CREATE INDEX IX_Customers_Phone ON Customers(Phone);
END
GO

-- =============================================
-- Table: Tables
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Tables]') AND type in (N'U'))
BEGIN
    CREATE TABLE Tables (
        TableID INT PRIMARY KEY IDENTITY(1,1),
        TableNumber INT UNIQUE NOT NULL,
        Capacity INT NOT NULL,
        Status VARCHAR(20) NOT NULL DEFAULT 'Available' CHECK (Status IN ('Available', 'Occupied', 'Reserved', 'Cleaning')),
        LocationZone NVARCHAR(50),
        AssignedServerID INT NULL FOREIGN KEY REFERENCES Employees(EmployeeID),
        CurrentOrderID INT NULL,
        OccupiedTime DATETIME,
        CurrentGuestCount INT,
        Shape VARCHAR(20) DEFAULT 'Square',
        LayoutX INT,
        LayoutY INT,
        LayoutWidth INT,
        LayoutHeight INT,
        IsActive BIT DEFAULT 1,
        Notes NVARCHAR(200)
    );

    CREATE INDEX IX_Tables_Status ON Tables(Status);
END
GO

-- =============================================
-- Table: Orders
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Orders]') AND type in (N'U'))
BEGIN
    CREATE TABLE Orders (
        OrderID INT PRIMARY KEY IDENTITY(1,1),
        OrderNumber VARCHAR(20) UNIQUE NOT NULL,
        TableNumber INT,
        ServerID INT NOT NULL FOREIGN KEY REFERENCES Employees(EmployeeID),
        OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
        Status VARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending', 'InProgress', 'Completed', 'Cancelled')),
        Subtotal DECIMAL(18,2) DEFAULT 0,
        TaxAmount DECIMAL(18,2) DEFAULT 0,
        TipAmount DECIMAL(18,2) DEFAULT 0,
        DiscountAmount DECIMAL(18,2) DEFAULT 0,
        TotalAmount DECIMAL(18,2) DEFAULT 0,
        PaymentStatus VARCHAR(20) NOT NULL DEFAULT 'Unpaid' CHECK (PaymentStatus IN ('Unpaid', 'Paid', 'PartiallyPaid', 'Refunded')),
        CustomerID INT NULL FOREIGN KEY REFERENCES Customers(CustomerID),
        Notes NVARCHAR(500),
        OrderType VARCHAR(20) NOT NULL DEFAULT 'DineIn' CHECK (OrderType IN ('DineIn', 'Takeout', 'Delivery')),
        IsActive BIT DEFAULT 1
    );

    CREATE INDEX IX_Orders_OrderNumber ON Orders(OrderNumber);
    CREATE INDEX IX_Orders_ServerID ON Orders(ServerID);
    CREATE INDEX IX_Orders_Status ON Orders(Status);
    CREATE INDEX IX_Orders_OrderDate ON Orders(OrderDate);
END
GO

-- =============================================
-- Table: OrderItems
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OrderItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE OrderItems (
        OrderItemID INT PRIMARY KEY IDENTITY(1,1),
        OrderID INT NOT NULL FOREIGN KEY REFERENCES Orders(OrderID),
        ProductID INT NOT NULL FOREIGN KEY REFERENCES Products(ProductID),
        Quantity INT NOT NULL CHECK (Quantity > 0),
        UnitPrice DECIMAL(18,2) NOT NULL,
        TotalPrice DECIMAL(18,2) NOT NULL,
        SpecialInstructions NVARCHAR(500),
        Status VARCHAR(20) DEFAULT 'Ordered' CHECK (Status IN ('Ordered', 'Preparing', 'Ready', 'Served', 'Voided')),
        CourseSequence INT,
        SentToKitchenTime DATETIME,
        ReadyTime DATETIME,
        ServedTime DATETIME,
        DiscountAmount DECIMAL(18,2) DEFAULT 0,
        IsVoided BIT DEFAULT 0,
        VoidReason NVARCHAR(200)
    );

    CREATE INDEX IX_OrderItems_OrderID ON OrderItems(OrderID);
    CREATE INDEX IX_OrderItems_ProductID ON OrderItems(ProductID);
    CREATE INDEX IX_OrderItems_Status ON OrderItems(Status);
END
GO

-- =============================================
-- Table: Payments
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Payments]') AND type in (N'U'))
BEGIN
    CREATE TABLE Payments (
        PaymentID INT PRIMARY KEY IDENTITY(1,1),
        OrderID INT NOT NULL FOREIGN KEY REFERENCES Orders(OrderID),
        PaymentMethod VARCHAR(20) NOT NULL CHECK (PaymentMethod IN ('Cash', 'CreditCard', 'DebitCard', 'MobilePayment', 'GiftCard')),
        Amount DECIMAL(18,2) NOT NULL CHECK (Amount >= 0),
        TransactionID VARCHAR(100),
        AuthorizationCode VARCHAR(50),
        CardLastFour VARCHAR(4),
        CardType VARCHAR(20),
        ProcessedDate DATETIME NOT NULL DEFAULT GETDATE(),
        Status VARCHAR(20) NOT NULL DEFAULT 'Pending' CHECK (Status IN ('Pending', 'Approved', 'Declined', 'Refunded', 'Voided')),
        CurrencyCode VARCHAR(3) DEFAULT 'USD',
        TenderedAmount DECIMAL(18,2),
        ChangeAmount DECIMAL(18,2),
        TipAmount DECIMAL(18,2) DEFAULT 0,
        ReferenceNumber VARCHAR(50),
        Notes NVARCHAR(500),
        ProcessedByEmployeeID INT,
        RefundAmount DECIMAL(18,2),
        RefundDate DATETIME,
        RefundReason NVARCHAR(200)
    );

    CREATE INDEX IX_Payments_OrderID ON Payments(OrderID);
    CREATE INDEX IX_Payments_Status ON Payments(Status);
    CREATE INDEX IX_Payments_TransactionID ON Payments(TransactionID);
END
GO

-- =============================================
-- Insert Sample Data
-- =============================================

-- Sample Employees
INSERT INTO Employees (Username, PasswordHash, FullName, FirstName, LastName, Email, Phone, Role, HireDate, HourlyWage)
VALUES 
    ('admin', 'E10ADC3949BA59ABBE56E057F20F883E', 'Admin User', 'Admin', 'User', 'admin@restaurant.com', '555-0001', 'Manager', GETDATE(), 25.00),
    ('server1', 'E10ADC3949BA59ABBE56E057F20F883E', 'John Doe', 'John', 'Doe', 'john@restaurant.com', '555-0002', 'Server', GETDATE(), 12.00),
    ('server2', 'E10ADC3949BA59ABBE56E057F20F883E', 'Jane Smith', 'Jane', 'Smith', 'jane@restaurant.com', '555-0003', 'Server', GETDATE(), 12.00);
GO

-- Sample Products
INSERT INTO Products (SKU, Name, Description, Category, Price, Cost, IsAvailable, PrepTimeMinutes, Calories)
VALUES 
    ('APP-001', 'Buffalo Wings', 'Spicy chicken wings served with ranch', 'Appetizers', 12.99, 4.50, 1, 15, 650),
    ('APP-002', 'Mozzarella Sticks', 'Breaded mozzarella with marinara sauce', 'Appetizers', 9.99, 3.00, 1, 10, 450),
    ('ENT-001', 'Classic Burger', 'Angus beef burger with lettuce, tomato, onion', 'Entrees', 15.99, 6.00, 1, 20, 800),
    ('ENT-002', 'Grilled Salmon', 'Atlantic salmon with lemon butter', 'Entrees', 24.99, 10.00, 1, 25, 550),
    ('BEV-001', 'Coca-Cola', 'Fountain soft drink', 'Beverages', 2.99, 0.50, 1, 1, 150),
    ('DES-001', 'Chocolate Cake', 'Rich chocolate layer cake', 'Desserts', 7.99, 2.50, 1, 5, 450);
GO

-- Sample Tables
INSERT INTO Tables (TableNumber, Capacity, Status, LocationZone)
VALUES 
    (1, 2, 'Available', 'Indoor'),
    (2, 4, 'Available', 'Indoor'),
    (3, 6, 'Available', 'Indoor'),
    (4, 2, 'Available', 'Patio'),
    (5, 4, 'Available', 'Patio');
GO

PRINT 'Database setup completed successfully!';
GO
