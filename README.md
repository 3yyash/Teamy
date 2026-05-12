# Teamy Sports Booking Platform

A modern **ASP.NET Core MVC** application for managing football playground bookings, team management, coach services, and integrated payment processing. Built as a demonstration project showcasing best practices in enterprise web development.

## Table of Contents

- [Features](#features)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Quick Start](#quick-start)
- [Project Structure](#project-structure)
- [Database & Seeding](#database--seeding)
- [Default Credentials](#default-credentials)
- [Features Overview](#features-overview)
- [Configuration](#configuration)
- [Troubleshooting](#troubleshooting)
- [Technologies](#technologies-used)

---

## Features

### Playground Management
- Browse and search available football fields
- View detailed field information (location, pricing, facilities)
- Field ratings and reviews system

### Team Management
- Create and manage football teams
- Add team members and manage roles
- Track team statistics (wins, losses, draws)
- Team skill level classification

### Booking System
- Book football playgrounds by date and time
- Real-time availability checking
- Booking status tracking (pending, confirmed, cancelled)
- Booking history

### Coach Services
- Browse available coaches
- View coach expertise and pricing
- Book coaching sessions

### Payment Processing
- Integrated payment system
- Payment history tracking
- Multiple payment status states

### User Management
- User registration and authentication
- Role-based access control (Admin, Coach, Player)
- User profile management

---

## Prerequisites

Before you begin, ensure you have the following installed:

### Required:
- **.NET 8 SDK** ([Download](https://dotnet.microsoft.com/download/dotnet/8.0))
- **SQL Server LocalDB, SQL Server Express, or SQL Server 2019+** ([Download LocalDB](https://learn.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb))

### Optional:
- **Visual Studio 2022** or **Visual Studio Code**
- **SQL Server Management Studio** (SSMS) for database administration

---

## Installation

### Step 1: Clone the Repository

```bash
git clone https://github.com/yourusername/Teamy.git
cd Teamy
```

### Step 2: Install SQL Server (if not already installed)

Download and install one of the following:
- **SQL Server LocalDB** (lightweight, recommended for development)
- **SQL Server Express** (full-featured, free)

For Windows, use the SQL Server installer:
```bash
# Verify LocalDB installation
sqllocaldb instances
```

### Step 3: Restore Dependencies

```bash
dotnet restore
```

---

## Quick Start

### Option 1: Using Batch File (Windows - Recommended)

```bash
# First time only - setup
double-click setup-project.bat

# Run the project
double-click start-project.bat
```

### Option 2: Using .NET CLI

```bash
# Build the project
dotnet build

# Run the project
dotnet run
```

The application will:
- Restore NuGet packages
- Apply Entity Framework Core migrations
- Seed the database with sample data
- Start the web server
- Open the application in your browser

**Access the application at:** `http://localhost:5025`

---

## Project Structure

```
Teamy/
├── Controllers/              # MVC Controllers
│   ├── AuthController.cs     # Authentication & Authorization
│   ├── BookingController.cs  # Booking management
│   ├── CoachController.cs    # Coach services
│   ├── FieldController.cs    # Playground management
│   ├── PaymentController.cs  # Payment processing
│   └── TeamController.cs     # Team management
│
├── Models/                   # Data Models
│   ├── User.cs              # User entity
│   ├── Team.cs              # Team entity
│   ├── Field.cs             # Playground entity
│   ├── Booking.cs           # Booking entity
│   ├── Coach.cs             # Coach entity
│   ├── Payment.cs           # Payment entity
│   └── AppRole.cs           # Role entity
│
├── Services/                 # Business Logic Layer
│   ├── AuthService.cs       # Authentication service
│   ├── BookingService.cs    # Booking management service
│   ├── TeamService.cs       # Team management service
│   ├── FieldService.cs      # Playground service
│   ├── CoachService.cs      # Coach service
│   ├── PaymentService.cs    # Payment service
│   └── CurrentUserService.cs # Current user context
│
├── Views/                    # MVC Views (UI)
│   ├── Auth/                # Authentication views
│   ├── Booking/             # Booking views
│   ├── Team/                # Team management views
│   ├── Coach/               # Coach views
│   ├── Field/               # Playground views
│   ├── Payment/             # Payment views
│   └── Shared/              # Shared layouts & components
│
├── ViewModels/              # View Model classes
│   ├── AuthViewModels.cs
│   ├── BookingViewModels.cs
│   ├── TeamViewModels.cs
│   └── HomeViewModels.cs
│
├── Data/                    # Data Access Layer
│   ├── TeamyDbContext.cs    # Entity Framework DbContext
│   ├── DatabaseSeeder.cs    # Database initialization
│   └── Migrations/          # EF Core migrations
│
├── wwwroot/                 # Static Files
│   ├── css/                 # Stylesheets
│   ├── js/                  # JavaScript files
│   ├── images/              # Image assets
│   └── lib/                 # Client libraries
│
├── Properties/
│   └── launchSettings.json  # Launch configuration
│
├── Program.cs              # Application entry point
├── MVC.csproj             # Project file
├── appsettings.json       # Configuration
├── README.md              # This file
└── .gitignore            # Git ignore rules
```

---

## Database & Seeding

### Database Configuration

The application uses **SQL Server** with Entity Framework Core.

**Connection String:**
```
Server=(localdb)\MSSQLLocalDB;Database=TeamyDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

**Database Name:** `TeamyDB`

### Automatic Migration & Seeding

On application startup, the following occurs automatically:

1. **Database Migration** - Creates/updates all database tables
2. **Roles Seeding** - Initializes role-based access control:
   - Admin - Full system access
   - Coach - Coach management capabilities
   - Player - Standard user access

3. **Admin User Seeding** - Creates default admin account
4. **Sample Data** - Populates database with:
   - 7 Football Playgrounds
   - 3 Teams
   - 8+ Egyptian Users
   - 2 Coaches
   - 7 Bookings
   - 7 Payments

### Seeding Configuration

Edit `appsettings.json` to customize the default admin account:

```json
{
  "SeedAdmin": {
    "Name": "Teamy Admin",
    "Email": "admin@teamy.com",
    "Password": "Admin@123",
    "Phone": "01000000001"
  }
}
```

View the seeding logic in [Data/DatabaseSeeder.cs](Data/DatabaseSeeder.cs)

---

## Default Credentials

### Admin Account

| Field | Value |
|-------|-------|
| Email | admin@teamy.com |
| Password | Admin@123 |
| Role | Admin |

### Sample Test Accounts

The database is seeded with additional test users for each role. Check the database or application dashboard for details.

---

## Features Overview

### 1. Authentication & Authorization
- User registration and login
- Role-based access control (RBAC)
- Session management
- Secure password handling

### 2. Playground Booking
- Browse available playgrounds
- Filter by location, price, and facilities
- Check real-time availability
- Make instant bookings
- View booking history

### 3. Team Management
- Create and manage teams
- Invite and manage team members
- Track team performance metrics
- View upcoming matches

### 4. Coach Services
- Explore available coaches
- View coach credentials and ratings
- Book coaching sessions
- Track coaching history

### 5. Payment Processing
- Integrated payment system
- Payment status tracking
- Transaction history
- Multiple payment methods

---

## Configuration

### Application Settings

Edit `appsettings.json` for global configuration:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=TeamyDB;..."
  },
  "SeedAdmin": {
    "Name": "Your Admin Name",
    "Email": "your-email@example.com",
    "Password": "Your@Password123",
    "Phone": "+1234567890"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### Port Configuration

Default port: `5025`

To change the port, edit `Properties/launchSettings.json`:

```json
{
  "profiles": {
    "http": {
      "applicationUrl": "http://localhost:YOUR_PORT"
    }
  }
}
```

---

## Troubleshooting

### Issue: SQL Server is unavailable

**Solution:** Ensure SQL Server LocalDB or SQL Server Express is installed and running:

```bash
# Check LocalDB instances
sqllocaldb instances

# Start LocalDB (if needed)
sqllocaldb start mssqllocaldb
```

### Issue: .NET 8 SDK not found

**Solution:** Download and install .NET 8 SDK:
- [Download .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)

### Issue: Port 5025 is already in use

**Solution:** Change the port in `Properties/launchSettings.json` or kill the process:

```bash
# Find process using port 5025
netstat -ano | findstr :5025

# Kill the process (replace PID with actual process ID)
taskkill /PID YOUR_PID /F
```

### Issue: dotnet ef command not found

**Solution:** Install Entity Framework Core CLI tools:

```bash
# Install globally
dotnet tool install --global dotnet-ef

# Or run setup script
double-click setup-project.bat
```

### Issue: Database migration errors

**Solution:** Clean and rebuild the project:

```bash
# Clean build artifacts
dotnet clean

# Restore packages
dotnet restore

# Rebuild
dotnet build

# Run migrations manually (if needed)
dotnet ef database update
```

---

## Technologies Used

### Backend
- **Framework:** ASP.NET Core 8.0
- **ORM:** Entity Framework Core 8.0
- **Database:** SQL Server (LocalDB/Express)
- **Authentication:** Session-based plus optional Google OAuth
- **Architecture:** MVC (Model-View-Controller)

---

## Google OAuth Setup

Google sign-in is fully wired, but it requires real Google OAuth credentials.

Add these values in `appsettings.json`, user secrets, or environment variables:

```json
"Authentication": {
  "Google": {
    "ClientId": "YOUR_GOOGLE_CLIENT_ID",
    "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
  }
}
```

Use this redirect URI in Google Cloud Console:

```text
https://localhost:5001/signin-google
```

For the local script URL, also add:

```text
http://localhost:5087/signin-google
```

### Frontend
- **HTML5** - Markup
- **CSS3** - Styling
- **Bootstrap** - Responsive design
- **JavaScript** - Client-side interactions
- **Razor Views** - Dynamic content

### Development Tools
- **IDE:** Visual Studio 2022 / VS Code
- **Package Manager:** NuGet
- **Version Control:** Git
- **Database Tool:** SQL Server Management Studio (SSMS)

---

## License

This project is provided as-is for educational and demonstration purposes.

---

## Contributing

Contributions are welcome! Please feel free to fork the repository and submit pull requests.

---

## FAQ

**Q: Can I use this project for production?**
A: This is a demo/educational project. For production use, implement additional security measures, proper error handling, and scalability improvements.

**Q: How do I reset the database?**
A: Delete the database from SQL Server Management Studio or use the connection string to drop and recreate it. The application will recreate it on next startup.

**Q: Can I deploy this to Azure or another cloud provider?**
A: Yes, but you will need to:
1. Set up a cloud SQL Server instance
2. Update the connection string
3. Deploy the application using CI/CD pipelines

**Q: How do I add new features?**
A: Follow the MVC pattern:
1. Create a model in Models/
2. Create a service in Services/
3. Create a controller in Controllers/
4. Create views in Views/

---

## Support

For issues, questions, or suggestions, please open an issue on GitHub or contact the development team.

---

**Last Updated:** May 2026
**Version:** 1.0.0
