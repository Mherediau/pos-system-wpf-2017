# Restaurant Point of Sale System - WPF 2017

## Project Overview

**Project Name:** Restaurant POS System  
**Year:** 2017  
**Client:** Mid-sized restaurant chain (5 locations)  
**Industry:** Hospitality / Food Service  
**Team Size:** 3 developers  
**Role:** Lead Developer

### Business Context

Developed a modern point-of-sale system for a restaurant chain that needed to replace their outdated POS terminals. The system needed to handle:

- Multi-location restaurant operations
- Touch-screen interface for waitstaff
- Kitchen display integration
- Payment processing (credit cards, cash, mobile payments)
- Table management and order tracking
- Real-time inventory management
- Integration with accounting software

The solution served 50+ waitstaff across 5 locations, processing 2,000+ daily transactions with real-time synchronization and offline capabilities.

## Technology Stack

| Technology         | Version                               | Purpose                           |
| ------------------ | ------------------------------------- | --------------------------------- |
| **Framework**      | .NET Framework 4.6.1                  | Application foundation            |
| **UI**             | WPF (Windows Presentation Foundation) | Rich desktop UI                   |
| **Language**       | C# 6.0                                | Primary language                  |
| **Pattern**        | MVVM (Model-View-ViewModel)           | UI architecture                   |
| **MVVM Framework** | Prism 6.3                             | Navigation, DI, event aggregation |
| **DI Container**   | Unity 5.8                             | Dependency injection              |
| **ORM**            | Entity Framework 6.2                  | Data access                       |
| **Database**       | SQL Server 2014                       | Data storage                      |
| **Payment**        | Stripe.NET 28.0                       | Payment processing                |
| **Reporting**      | Crystal Reports 13.0                  | Business reports                  |
| **Logging**        | NLog 4.4                              | Application logging               |
| **IDE**            | Visual Studio 2017                    | Development environment           |

## Architecture

### MVVM Pattern with Prism

```
┌─────────────────────────────────────────────────────────────┐
│                         View Layer (XAML)                    │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │   OrderView  │  │  PaymentView │  │ TableMgmtView│     │
│  └──────────────┘  └──────────────┘  └──────────────┘     │
└───────────────────────────┬─────────────────────────────────┘
                            │ Data Binding
┌───────────────────────────▼─────────────────────────────────┐
│                      ViewModel Layer                         │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │OrderViewModel│  │PaymentViewModel││TableViewModel│     │
│  │  Commands    │  │  Notifications │  │  Navigation  │     │
│  └──────────────┘  └──────────────┘  └──────────────┘     │
└───────────────────────────┬─────────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────┐
│                      Service Layer                           │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │OrderService  │  │PaymentService│  │InventoryServ │     │
│  └──────────────┘  └──────────────┘  └──────────────┘     │
└───────────────────────────┬─────────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────┐
│                    Repository Layer                          │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │OrderRepo     │  │ProductRepo   │  │CustomerRepo  │     │
│  └──────────────┘  └──────────────┘  └──────────────┘     │
└───────────────────────────┬─────────────────────────────────┘
                            │
┌───────────────────────────▼─────────────────────────────────┐
│                      Data Layer (EF6)                        │
│                    SQL Server 2014                           │
└─────────────────────────────────────────────────────────────┘
```

## Data Model

### Core Entities

#### **Products**

- ProductID (PK), SKU, Name, Description, Category, Price, Cost, TaxRate, IsActive, ImageUrl, Stock

#### **Orders**

- OrderID (PK), TableNumber, ServerID, OrderDate, Status, Subtotal, TaxAmount, TipAmount, TotalAmount, PaymentStatus

#### **OrderItems**

- OrderItemID (PK), OrderID (FK), ProductID (FK), Quantity, UnitPrice, SpecialInstructions, Status

#### **Customers**

- CustomerID (PK), Name, Email, Phone, LoyaltyPoints, TotalSpent, JoinDate

#### **Employees**

- EmployeeID (PK), Username, PasswordHash, FullName, Role, IsActive, HireDate

#### **Payments**

- PaymentID (PK), OrderID (FK), PaymentMethod, Amount, TransactionID, ProcessedDate, Status

#### **Tables**

- TableID (PK), TableNumber, Capacity, Status, LocationZone

## Key Features

### 1. Touch-Optimized UI

- Large, touch-friendly buttons and controls
- Swipe gestures for navigation
- Grid-based menu layout with images
- Quick access to frequently ordered items
- Customizable button sizes and layouts

### 2. Order Management

- Table assignment and tracking
- Split checks by item or amount
- Modify orders (add, remove, edit items)
- Special instructions and modifications
- Course timing (appetizers, mains, desserts)
- Order history and recall

### 3. Payment Processing

- Multiple payment methods (cash, credit/debit, mobile payments)
- Stripe integration for card processing
- Split payments (multiple cards, cash + card)
- Tip processing (percentage or fixed amount)
- Receipt printing
- Refunds and voids

### 4. Kitchen Display Integration

- Real-time order transmission to kitchen
- Order prioritization and timing
- Course sequencing
- Order status updates (preparing, ready)
- Special preparation instructions

### 5. Table Management

- Visual table layout map
- Table status (available, occupied, reserved)
- Server assignments
- Waiting list management
- Capacity management

### 6. Inventory Management

- Real-time stock tracking
- Low stock alerts
- Ingredient management
- Recipe costing
- Supplier management

### 7. Reporting

- Sales reports (daily, weekly, monthly)
- Server performance reports
- Top-selling items
- Payment method breakdown
- Tax reports for accounting
- Inventory valuation reports

### 8. Employee Management

- Role-based access control (Manager, Server, Host, Kitchen)
- Time clock integration
- Performance tracking
- Commission/tip distribution

## Technical Implementation

### MVVM with Prism

**Commands:**

```csharp
public ICommand AddToOrderCommand { get; private set; }
public ICommand ProcessPaymentCommand { get; private set; }

AddToOrderCommand = new DelegateCommand<Product>(AddToOrder, CanAddToOrder);
```

**Data Binding:**

```xml
<DataGrid ItemsSource="{Binding OrderItems}"
          SelectedItem="{Binding SelectedItem, Mode=TwoWay}"/>
<TextBlock Text="{Binding OrderTotal, StringFormat=C}"/>
```

**Navigation:**

```csharp
_regionManager.RequestNavigate("ContentRegion", nameof(OrderView));
```

### Entity Framework 6.2

**DbContext:**

```csharp
public class POSContext : DbContext
{
    public DbSet<Order> Orders { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Payment> Payments { get; set; }
}
```

**Repository Pattern:**

```csharp
public class OrderRepository : IOrderRepository
{
    private readonly POSContext _context;

    public async Task<Order> GetByIdAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderID == id);
    }
}
```

### Stripe Payment Integration

```csharp
var options = new ChargeCreateOptions
{
    Amount = (long)(order.TotalAmount * 100), // cents
    Currency = "usd",
    Description = $"Order #{order.OrderID}",
    Source = tokenId
};

var service = new ChargeService();
var charge = await service.CreateAsync(options);
```

## Security Features

### Authentication & Authorization

- User login with hashed passwords
- Role-based permissions
- Session management
- Automatic logout after inactivity

### Data Security

- SQL injection prevention (parameterized queries)
- PCI compliance for payment processing
- Encrypted connection strings
- Audit logging for sensitive operations

## Performance Optimizations

- **Lazy Loading:** ViewModels loaded on-demand
- **UI Virtualization:** Large lists use virtualized controls
- **Async Operations:** All I/O operations are asynchronous
- **Caching:** Frequently accessed data cached in memory
- **Connection Pooling:** Database connections pooled efficiently

## Deployment

### Installation

- ClickOnce deployment with automatic updates
- SQL Server database scripts included
- Configuration wizard for initial setup
- Multi-location support with centralized database

### System Requirements

- Windows 7/10 (64-bit)
- .NET Framework 4.6.1
- SQL Server 2014+ (Express or Standard)
- Touch-screen display (1024x768 minimum)
- Internet connection for payment processing

## Lessons Learned

### Successes

- **MVVM Pattern:** Clean separation of concerns, highly testable
- **Touch UI:** Large buttons and intuitive gestures improved efficiency
- **Offline Mode:** Local caching allowed operations during connectivity issues
- **Real-time Updates:** SignalR integration for kitchen display synchronization

### Challenges

- **Touch Calibration:** Different touch screens required calibration
- **Payment Processing:** Stripe integration required careful error handling
- **Multi-location Sync:** Database replication challenges with distributed locations
- **Performance:** Large menus with images required optimization

## Future Improvements

- **Mobile App:** iOS/Android app for customers to order and pay
- **QR Code Menus:** Contactless menu viewing
- **Online Ordering:** Integration with third-party delivery services
- **Loyalty Program:** Enhanced customer rewards and promotions
- **Analytics Dashboard:** Real-time business intelligence
- **Voice Orders:** Voice recognition for order entry
- **Tablet Integration:** iPad/Android tablet support for servers

## Project Metrics

- **Development Time:** 5 months
- **Team Size:** 3 developers
- **Lines of Code:** ~25,000
- **Number of Locations:** 5
- **Daily Transactions:** 2,000+
- **Concurrent Users:** 50+
- **Uptime:** 99.5%
- **Average Transaction Time:** <60 seconds

---

## 📄 License

MIT License - Portfolio demonstration project
