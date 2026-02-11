# Logistics & Inventory Management System

An ASP.NET Core MVC application for managing logistics and inventory operations using Entity Framework Core and MS SQL Server.

## Project Structure

```
LogisticsInventorySystem/
├── Controllers/          # MVC Controllers
├── Views/               # MVC Views
├── Models/              # Data Models
├── Data/                # Entity Framework Core DbContext and migrations
├── wwwroot/             # Static files (CSS, JS, images)
├── appsettings.json     # Configuration file
├── Program.cs           # Application startup configuration
└── LogisticsInventorySystem.csproj  # Project file
```

## Prerequisites

- .NET 8.0 SDK or higher
- SQL Server 2019 or higher (Express, Standard, or Enterprise edition)
- Visual Studio Code or Visual Studio 2022

## Getting Started

### 1. Database Configuration

Update the connection string in `appsettings.json` if needed:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=(local);Database=LogisticsDB;Trusted_Connection=true;MultipleActiveResultSets=true;Encrypt=false;"
}
```

**Connection String Parameters:**
- `Server`: SQL Server instance (use `(local)` for local instance or server name/IP for remote)
- `Database`: Database name (LogisticsDB)
- `Trusted_Connection`: Set to `true` for Windows Authentication
- `MultipleActiveResultSets`: Enables MARS (useful for complex queries)
- `Encrypt`: Set to `false` for local development (use `true` for production)

### 2. Create the Database

Run Entity Framework Core migrations to create the database:

```bash
dotnet ef database update
```

**Note:** If you encounter errors with the migration, you may need to create migrations first:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 3. Build the Project

```bash
dotnet build
```

### 4. Run the Application

```bash
dotnet run
```

The application will be available at `https://localhost:5001` or `http://localhost:5000`.

## Entity Framework Core Setup

The project is configured with:
- **Provider:** Microsoft.EntityFrameworkCore.SqlServer 8.0.0
- **Tools:** Microsoft.EntityFrameworkCore.Tools 8.0.0 for migrations
- **Context:** `ApplicationDbContext` in the `Data` folder

### Adding Models

1. Create your model classes in the `Models` folder
2. Add DbSet properties to `ApplicationDbContext.cs`
3. Create a migration: `dotnet ef migrations add <MigrationName>`
4. Update the database: `dotnet ef database update`

## Version Control

A `.gitignore` file has been configured to exclude:
- Build outputs (`bin/`, `obj/`)
- IDE files (`.vs/`, `.vscode/`)
- Database files (`*.db`, `*.sqlite`)
- NuGet packages

### Initialize Git Repository

If Git is installed on your system:

```bash
git init
git add .
git commit -m "Initial commit: ASP.NET Core MVC project with Entity Framework Core"
```

## Project Dependencies

- **Core Framework:** .NET 8.0
- **Web Framework:** ASP.NET Core MVC
- **ORM:** Entity Framework Core 8.0.0
- **Database Provider:** SQL Server (via Microsoft.Data.SqlClient)

## Next Steps

1. Define your business models in the `Models` folder
2. Update `ApplicationDbContext` with your DbSets
3. Create Entity Framework migrations
4. Implement your business logic in `Controllers`
5. Create views in the `Views` folder
6. Add static files (CSS, JavaScript) to `wwwroot` folder

## Troubleshooting

### Database Connection Issues
- Ensure SQL Server is running
- Verify the connection string with the correct server name/IP
- Check Windows Firewall settings if using remote SQL Server

### Entity Framework Migration Issues
- Delete `Migrations` folder and `*.db` files to start fresh
- Ensure `ApplicationDbContext` is properly configured
- Run `dotnet ef database update` after creating migrations

### Build Errors
- Run `dotnet restore` to restore NuGet packages
- Clear the `bin` and `obj` directories
- Ensure .NET 8.0 SDK is installed: `dotnet --version`

## Support

For more information on ASP.NET Core MVC and Entity Framework Core, visit:
- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core Documentation](https://docs.microsoft.com/ef/core)
