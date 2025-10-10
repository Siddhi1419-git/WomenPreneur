
## Project Overview

**WomenPreneur** addresses the challenges faced by women entrepreneurs in reaching customers and building their businesses. The platform provides a complete digital ecosystem including product marketplace, success story sharing, and e-commerce functionality.

### Problem Statement
- Limited market access for local women entrepreneurs
- Lack of digital presence for women-owned businesses
- Community isolation and lack of peer support
- Need for trust-building mechanisms between buyers and sellers
- Economic empowerment opportunities for women in business

### Solution
- Digital marketplace for product listing and management
- Success story sharing platform for community building
- Complete e-commerce functionality with shopping cart and orders
- Role-based access for entrepreneurs and buyers
- Professional, responsive user interface

## Features Implemented

### 1. User Authentication & Authorization
- User registration with role-based access (Entrepreneur/Buyer)
- Secure login with BCrypt password hashing
- Profile management with picture upload
- Session-based authentication
- Role-based access control

### 2. Product Management System
- Complete CRUD operations for products
- Image upload functionality with local storage
- Product validation and owner verification
- Contact information for direct communication
- Professional product listings

### 3. E-commerce Functionality
- Shopping cart with session storage
- Order processing and management
- Order tracking and status updates
- Complete order lifecycle management

### 4. Success Stories Platform
- Story publishing for entrepreneurs
- Community display on homepage
- Profile integration with stories
- Inspiration hub for community building
- Featured stories showcase

### 5. Professional UI/UX
- Responsive design for all devices
- Modern styling with animations and hover effects
- Professional branding and typography
- Intuitive navigation and user experience
- Mobile-first approach

## Technology Stack

### Backend
- **Framework**: ASP.NET Core 9.0 MVC
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: Cookie-based with role-based authorization
- **Password Hashing**: BCrypt.Net
- **File Management**: Local file storage

### Frontend
- **CSS Framework**: Bootstrap 5.3.0
- **Icons**: Font Awesome 6.0.0
- **JavaScript**: jQuery 3.6.0
- **Styling**: Custom CSS with modern design principles

### Development Tools
- **IDE**: Visual Studio 2022
- **Version Control**: Git
- **Database Management**: SQL Server Management Studio
- **Package Manager**: NuGet

## Setup Instructions

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) or [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Visual Studio 2022](https://visualstudio.microsoft.com/vs/) (Recommended) or [VS Code](https://code.visualstudio.com/)

### Installation Steps

1. **Clone the Repository**
   ```bash
   git clone https://github.com/yourusername/WomenPreneur.git
   cd WomenPreneur
   ```

2. **Update Connection String**
   - Open `appsettings.json`
   - Update the connection string to point to your SQL Server instance:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=WomenPreneurDB;Trusted_Connection=true;MultipleActiveResultSets=true"
     }
   }
   ```

3. **Install Dependencies**
   ```bash
   dotnet restore
   ```

4. **Run Database Migrations**
   ```bash
   dotnet ef database update
   ```

5. **Run the Application**
   ```bash
   dotnet run
   ```

6. **Access the Application**
   - Open your browser and navigate to `https://localhost:7000`
   - The application will be running on the specified port

### First Time Setup

1. **Register as an Entrepreneur**
   - Click "Register" on the homepage
   - Select "Entrepreneur" role
   - Fill in your details and create account

2. **Register as a Buyer**
   - Click "Register" on the homepage
   - Select "Buyer" role
   - Fill in your details and create account

3. **Test the Features**
   - Create product listings (as Entrepreneur)
   - Browse products and add to cart (as Buyer)
   - Share success stories (as Entrepreneur)
   - Place orders and manage them

## Project Structure

```
WomenPreneur/
├── Controllers/                 # MVC Controllers
│   ├── AccountController.cs    # Authentication & Profile Management
│   ├── CartController.cs       # Shopping Cart Operations
│   ├── HomeController.cs       # Homepage & Success Stories
│   ├── OrdersController.cs     # Order Management
│   ├── ProductsController.cs   # Product CRUD Operations
│   └── StoriesController.cs    # Success Stories Management
├── Models/                     # Data Models
│   ├── User.cs                 # User Entity
│   ├── Product.cs              # Product Entity
│   ├── Story.cs                # Success Story Entity
│   ├── Order.cs                # Order Entity
│   ├── OrderItem.cs            # Order Item Entity
│   └── ShoppingCartItem.cs     # Shopping Cart Model
├── Views/                      # Razor Views
│   ├── Account/                # Authentication Views
│   ├── Cart/                   # Shopping Cart Views
│   ├── Home/                   # Homepage Views
│   ├── Orders/                 # Order Management Views
│   ├── Products/               # Product Management Views
│   ├── Stories/                # Success Stories Views
│   └── Shared/                 # Shared Layout Views
├── Data/                       # Database Context
│   └── WomenPreneurDbContext.cs
├── Services/                   # Business Logic Services
│   └── EmailNotificationService.cs
├── ViewModels/                 # View Models
│   ├── LoginViewModel.cs
│   └── RegisterViewModel.cs
├── Migrations/                 # Entity Framework Migrations
├── wwwroot/                    # Static Files
│   ├── css/                    # Custom Stylesheets
│   ├── js/                     # JavaScript Files
│   ├── images/                 # Product Images
│   └── uploads/                # User Uploads
├── Program.cs                  # Application Entry Point
├── appsettings.json           # Configuration
├── WomenPreneur.csproj        # Project File
└── README.md                  # Project Documentation
```

## Database Schema

### Core Tables

#### Users
- `Id` (Primary Key)
- `Name` (Required, Max 100 chars)
- `Email` (Required, Unique)
- `PasswordHash` (Required, BCrypt hashed)
- `Role` (Required: "Entrepreneur" or "Buyer")
- `ProfilePicturePath` (Optional)
- `ProfessionalTitle` (Optional, Max 100 chars)

#### Products
- `Id` (Primary Key)
- `Name` (Required, Max 150 chars)
- `Description` (Required, Max 500 chars)
- `Price` (Decimal 10,2)
- `PhotoPath` (Optional)
- `ContactInfo` (Required)
- `UserId` (Foreign Key to Users)

#### Stories
- `Id` (Primary Key)
- `Title` (Required, Max 200 chars)
- `Content` (Required)
- `PublishedOn` (DateTime)
- `UserId` (Foreign Key to Users)

#### Orders
- `Id` (Primary Key)
- `OrderNumber` (Required, Unique)
- `OrderDate` (DateTime)
- `Status` (Required: "Pending", "Confirmed", "Shipped", "Delivered", "Cancelled")
- `CustomerName` (Required)
- `CustomerEmail` (Required)
- `CustomerPhone` (Required)
- `ShippingAddress` (Required)
- `City`, `State`, `ZipCode` (Required)
- `TotalAmount` (Decimal 10,2)
- `PaymentMethod` (Optional)
- `PaymentStatus` (Optional)
- `TransactionId` (Optional)
- `Notes` (Optional)
- `BuyerId` (Foreign Key to Users)

#### OrderItems
- `Id` (Primary Key)
- `Quantity` (Required)
- `UnitPrice` (Decimal 10,2)
- `TotalPrice` (Decimal 10,2)
- `OrderId` (Foreign Key to Orders)
- `ProductId` (Foreign Key to Products)
- `EntrepreneurId` (Foreign Key to Users)















This platform has the potential to make a significant impact in empowering women entrepreneurs and could serve as a foundation for a real business venture.


