# WeCare - Care Service Platform

[![.NET 9](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![MAUI](https://img.shields.io/badge/MAUI-Cross%20Platform-purple.svg)](https://docs.microsoft.com/en-us/dotnet/maui/)
[![Blazor](https://img.shields.io/badge/Blazor-Server%20Side-orange.svg)](https://blazor.net/)

WeCare is a comprehensive care service platform that connects customers with care workers through multiple client applications. The platform provides job management, worker selection, booking systems, and real-time notifications across web, mobile, and admin interfaces.

## 📋 Table of Contents

- [Overview](#overview)
- [Architecture](#architecture)
- [Features](#features)
- [Technologies](#technologies)
- [Projects](#projects)
- [Getting Started](#getting-started)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Configuration](#configuration)
- [Usage](#usage)
- [API Documentation](#api-documentation)
- [Development](#development)
- [Debugging & Troubleshooting](#debugging--troubleshooting)
- [Docker Support](#docker-support)
- [Testing](#testing)
- [Security Considerations](#security-considerations)
- [Contributing](#contributing)
- [License](#license)

## 🎯 Overview

WeCare is a multi-platform solution designed to streamline the care service industry by providing:

- **Mobile Application**: Cross-platform mobile app for workers and customers
- **Web Application**: Razor Pages-based customer interface
- **Admin Portal**: Blazor-based administrative dashboard
- **API Services**: RESTful APIs for all platform interactions
- **Shared Library**: Common models and DTOs across all applications

## 🏗️ Architecture

The solution follows a clean, modular architecture with clear separation of concerns:

```
WeCare Solution
├── 📱 WeCareMauiApp          # Cross-platform mobile application
├── 🌐 WeCareWebApp # Customer web interface (Razor Pages)
├── 👨‍💼 AdminBlazorWebApp      # Administrative dashboard (Blazor)
├── 🔌 WeCareWebApis          # RESTful API services
└── 📚 WeCare.CoreLib         # Shared models and DTOs
```

## ✨ Features

### Mobile Application (MAUI)
- **Cross-platform compatibility** (iOS, Android, Windows, macOS)
- **Worker & Customer interfaces** with role-based navigation
- **Job management** - Browse, apply, and manage care jobs
- **Real-time notifications** with local notification support
- **Profile management** with ratings and reviews
- **Location services** and geocoding integration
- **Dark/Light theme support**
- **Offline data caching**

### Web Application (Razor Pages)
- **Customer portal** for job posting and management
- **Responsive design** for desktop and mobile browsers
- **Secure authentication** and authorization
- **Integration with API services**

### Admin Portal (Blazor)
- **Administrative dashboard** for platform management
- **User management** and oversight
- **System monitoring** and configuration
- **Real-time updates** with Blazor Server

### API Services
- **RESTful API design** with Swagger documentation
- **Entity Framework Core** with SQL Server
- **Geospatial support** with NetTopologySuite
- **Comprehensive data models** for all business entities

## 🛠️ Technologies

### Frontend
- **.NET 9** - Latest .NET framework
- **.NET MAUI** - Cross-platform mobile and desktop
- **Blazor Server** - Interactive web UI
- **ASP.NET Core Razor Pages** - Server-side web application
- **XAML** - Declarative UI markup
- **Community Toolkit MVVM** - MVVM pattern implementation

### Backend
- **ASP.NET Core Web API** - RESTful service layer
- **Entity Framework Core** - Object-relational mapping
- **SQL Server** - Primary database
- **NetTopologySuite** - Geospatial data handling
- **Swagger/OpenAPI** - API documentation

### Mobile Features
- **Local Notifications** - Cross-platform notifications
- **Memory Caching** - Performance optimization
- **HTTP Client** - API communication
- **Geocoding Services** - Location-based features

## 📁 Projects

### WeCareMauiApp
The main mobile application targeting multiple platforms:
- **Target Frameworks**: iOS, Android, macOS Catalyst, Windows
- **Key Features**: Worker/customer interfaces, job management, notifications
- **Architecture**: MVVM pattern with dependency injection

### WeCareWebApp
Customer-facing web application:
- **Framework**: ASP.NET Core Razor Pages
- **Target**: .NET 9
- **Purpose**: Customer portal for web-based interactions

### AdminBlazorWebApp
Administrative dashboard:
- **Framework**: Blazor Server
- **Target**: .NET 9
- **Purpose**: Platform administration and management

### WeCareWebApis
Backend API services:
- **Framework**: ASP.NET Core Web API
- **Database**: SQL Server with Entity Framework Core
- **Features**: Complete CRUD operations, geospatial queries

### WeCare.CoreLib
Shared library containing:
- **Models**: Core business entities
- **DTOs**: Data transfer objects
- **Interfaces**: Service contracts

## 🚀 Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (17.8 or later) or [Visual Studio Code](https://code.visualstudio.com/)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) (LocalDB is sufficient for development)

**For Mobile Development:**
- **Android**: Android SDK 21+ and Android development workload
- **iOS**: Xcode 15+ and iOS development workload (macOS required)
- **Windows**: Windows 10 version 1903+ and Windows development workload

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/S-iba/TalentConnectRepo.git
   cd TalentConnectRepo/WeCareSln
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update database connection string** in `WeCareWebApis/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=WeCareDb;Trusted_Connection=True;"
     }
   }
   ```

4. **Run Entity Framework migrations**
   ```bash
   cd WeCareWebApis
   dotnet ef database update
   ```

5. **Build the solution**
   ```bash
   dotnet build
   ```

### Configuration

#### API Services
Configure the API base URL in the mobile app. Update `HttpClient` or `BaseAddress` configuration in `WeCareMauiApp/ViewModels` for local testing.

#### Database
Update connection strings in:
- `WeCareWebApis/appsettings.json` for API services
- Other configuration files as needed

## 📖 Usage

### Running the Applications

#### Command Line Interface

**Web API:**
```bash
# Restore & build
dotnet restore WeCareWebApis
dotnet build WeCareWebApis

# Run
dotnet run --project WeCareWebApis
```
Look for the printed HTTPS URL. Swagger documentation is available at `/swagger` when in Development mode.

**MAUI App:**
```bash
# Build
dotnet build WeCareMauiApp
```
*Note: For deployment to device/emulator, use Visual Studio IDE for full toolchain support.*

#### Visual Studio

1. **Open solution** in Visual Studio
2. **Set startup projects:**
   - API: `WeCareWebApis`
   - MAUI: `WeCareMauiApp` (choose target device/emulator)
3. **Start debugging** with **F5** or **Debug > Start Debugging**
4. **Monitor output** using **Output** and **Error List** panes

### Mobile Application Flow

1. **Role Selection** - Choose between Worker and Customer roles
2. **User Selection** - Select or create user profile
3. **Main Interface** - Access role-specific features:
 - **Workers**: Browse available jobs, manage applications
   - **Customers**: Post jobs, manage bookings, view worker profiles

## 📚 API Documentation

When running the API services, Swagger documentation is available at:
- **Development**: `https://localhost:[port]/swagger`
- **Production**: `[your-domain]/swagger`

The API provides comprehensive endpoints for:
- **User Management** - Workers, customers, authentication
- **Job Operations** - CRUD operations for care jobs
- **Booking Services** - Appointment scheduling and management
- **Location Services** - Geospatial queries and geocoding
- **Reviews & Ratings** - Feedback and rating systems

## 💻 Development

### Code Structure
- **Interface-first services** for better testability
- **Dependency injection** registration in `Program.cs`
- **MVVM pattern** with testable ViewModels
- **Separation of concerns** across all layers

### Best Practices
- Keep ViewModels UI-logic-free for better testability
- Follow established patterns throughout the solution
- Use the shared `WeCare.CoreLib` for common models and DTOs
- Implement proper error handling and logging

## 🐛 Debugging & Troubleshooting

### Common Issues

**XAML Errors** (e.g., `XLS0101: The end of the string was not found.`)
- Usually caused by unclosed quotes, missing `>` on tags, or stray characters
- Check attribute quoting and matching start/end tags in XAML files
- Use **Error List** and **Output** panes for exact file/line information

**Database Connection Failures**
- Verify `DefaultConnection` string in `appsettings.json`
- Ensure SQL Server availability (or Docker container is running)
- Check console output for detailed error messages

**Seed Exceptions**
- Logged in `Program.cs` during database initialization
- Check console output for stack traces and error details

**Swagger Not Accessible**
- Confirm `ASPNETCORE_ENVIRONMENT` is set to `Development`
- Or temporarily remove environment condition in `Program.cs`

## 🐳 Docker Support

### SQL Server Container

Start a SQL Server container for local development:

```yaml
version: '3.8'
services:
  db:
    image: mcr.microsoft.com/mssql/server:2019-latest
 environment:
SA_PASSWORD: "Your_password123"
      ACCEPT_EULA: "Y"
    ports:
 - "1433:1433"
```

**Usage:**
1. **Start container**: `docker-compose up -d`
2. **Connect**: `Server=localhost,1433;User Id=sa;Password=Your_password123;`
3. **Update connection string** in `appsettings.json` accordingly

Optionally, create a complete `docker-compose.yml` that includes both SQL Server and the Web API for integrated local testing.

## 🧪 Testing

### Recommended Testing Strategy

**Unit Tests:**
- Use xUnit/NUnit for services and ViewModels
- Mock DbContext or repositories for isolated testing
- Test business logic without UI dependencies

**Integration Tests:**
- Test controllers against in-memory or test SQL instance
- Validate API endpoints and data flow
- Test complete user workflows

**CI/CD Pipeline:**
- Build solution and run unit tests
- Run static code analyzers
- Validate EF migrations with `dotnet ef migrations script`
- Publish API artifacts
- Use GitHub Actions with matrix builds for cross-platform support

## 🔒 Security Considerations

### Development vs Production

**⚠️ Important Security Notes:**

- **Do not run** `EnsureCreated()` + seeding in production without proper safeguards
- **Use migrations** instead of `EnsureCreated()` for production deployments
- **Store credentials securely** using:
  - Environment variables
  - Azure Key Vault
  - Other secure secret management solutions
- **Never commit** database credentials in `appsettings.json`

### Production Checklist

- [ ] Review and configure CORS policies
- [ ] Implement proper authentication & authorization
- [ ] Secure all API endpoints appropriately
- [ ] Use HTTPS everywhere
- [ ] Implement rate limiting
- [ ] Configure proper logging and monitoring

## 🤝 Contributing

1. **Fork** the repository
2. **Create** a feature branch (`git checkout -b feature/amazing-feature`)
3. **Follow** existing patterns:
   - Interface-first services
   - DI registration in `Program.cs`
   - Keep ViewModels testable and UI-logic-free
4. **Add tests** for new functionality
5. **Update documentation** for any breaking changes
6. **Commit** your changes (`git commit -m 'Add some amazing feature'`)
7. **Push** to the branch (`git push origin feature/amazing-feature`)
8. **Open** a Pull Request

### Development Guidelines

- Follow established code patterns and conventions
- Ensure all new features include appropriate tests
- Update this README for significant changes
- Use meaningful commit messages

## 📄 License

Add a `LICENSE` file to the repository root (e.g., MIT License) if you plan to publish under an open source license.

## 📞 Support & Contact

- **Repository**: [https://github.com/S-iba/TalentConnectRepo](https://github.com/S-iba/TalentConnectRepo)
- **Issues**: Create an issue in the GitHub repository
- **Branch**: `main` (originally `Maui_Trial`)

For questions or support, please open an issue in the GitHub repository.

---

**WeCare Platform** - Connecting communities through quality care services.
