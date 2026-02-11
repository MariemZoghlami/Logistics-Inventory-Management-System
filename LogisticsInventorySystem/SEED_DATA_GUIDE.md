# Database Seed Data Guide

## Overview

The application automatically seeds the database with initial data on startup if the database is empty. This ensures you have test data available for development and testing.

## Seeded Data Summary

### Users (Auto-Created on Startup)

| Email | Password | Role | Name |
|-------|----------|------|------|
| admin@example.com | Admin@123 | Admin | Admin User |
| user@example.com | User@123 | User | Regular User |

### Products

| Name | SKU | Price | Quantity |
|------|-----|-------|----------|
| Laptop | LAPTOP-001 | $1,299.99 | 50 |
| Mouse | MOUSE-001 | $19.99 | 200 |

### Warehouses

| Name | Location |
|------|----------|
| Main Warehouse | New York |
| Secondary Warehouse | Los Angeles |

### Inventory

| Product | Warehouse | Quantity |
|---------|-----------|----------|
| Laptop | Main Warehouse (New York) | 50 |
| Mouse | Secondary Warehouse (Los Angeles) | 200 |

### Orders

| ID | Product | Warehouse | Quantity | Status | OrderDate |
|----|---------|-----------|----------|--------|-----------|
| 1 | Laptop | Main Warehouse | 10 | Pending | Today (UTC) |
| 2 | Mouse | Secondary Warehouse | 20 | Shipped | Today (UTC) |

### Shipments

| ID | Order | Shipped From | Shipped To | Status |
|----|-------|--------------|-----------|--------|
| 1 | Order 1 (Laptops) | Main Warehouse | New York Distribution Center | In Transit |
| 2 | Order 2 (Mice) | Secondary Warehouse | Los Angeles Distribution Center | In Transit |

## Quick Start - Testing with Seed Data

### 1. Run the Application

```bash
dotnet run
```

On startup, the DbInitializer will automatically:
- Apply any pending database migrations
- Check if the database is empty
- If empty, seed all the data shown above
- If data already exists, skip seeding (to prevent duplicates)

### 2. Login with Admin Account

```bash
curl -X POST https://localhost:7000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@example.com",
    "password": "Admin@123"
  }'
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 60,
  "userId": 1,
  "email": "admin@example.com",
  "role": "Admin"
}
```

### 3. Get All Products (Any Authenticated User)

```bash
ADMIN_TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X GET https://localhost:7000/api/products \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

**Response:**
```json
[
  {
    "id": 1,
    "name": "Laptop",
    "sku": "LAPTOP-001",
    "description": "High-performance laptop for professionals",
    "price": 1299.99,
    "quantity": 50
  },
  {
    "id": 2,
    "name": "Mouse",
    "sku": "MOUSE-001",
    "description": "Wireless ergonomic mouse",
    "price": 19.99,
    "quantity": 200
  }
]
```

### 4. Get All Warehouses

```bash
curl -X GET https://localhost:7000/api/warehouses \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

### 5. Get All Inventory

```bash
curl -X GET https://localhost:7000/api/inventories \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

### 6. Get All Orders

```bash
curl -X GET https://localhost:7000/api/orders \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

### 7. Get All Shipments

```bash
curl -X GET https://localhost:7000/api/shipments \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

## How Seed Data Works

### Initialization Process

1. **Application Starts** → `Program.cs` builds the app
2. **DbInitializer Called** → After app build, before `app.Run()`
3. **Database Migration** → `context.Database.Migrate()` applies pending migrations
4. **Duplicate Check** → Checks if `Users` table has data
   - If yes: Exit early (database already seeded)
   - If no: Proceed with seeding
5. **Data Seeding** → In order:
   - Users (with hashed passwords)
   - Products
   - Warehouses
   - Inventory
   - Orders
   - Shipments
6. **Relationships Set** → Foreign keys are properly configured

### Implementation Details

**File:** [Data/DbInitializer.cs](Data/DbInitializer.cs)

```csharp
public static void Initialize(ApplicationDbContext context)
{
    context.Database.Migrate();
    
    // Check if already seeded
    if (context.Users.Any())
    {
        return; // Already seeded, exit
    }
    
    // Seed data...
    // Uses PasswordHashService to hash user passwords
    // Validates foreign key relationships before seeding
}
```

**Called from:** [Program.cs](Program.cs)

```csharp
// Initialize database with seed data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    DbInitializer.Initialize(context);
}
```

## Security Considerations

✅ **What's Done:**
- User passwords are hashed using PBKDF2 with 10,000 iterations (not stored as plain text)
- Seed data includes both Admin and User roles for testing RBAC
- Admin user is created for testing admin-only endpoints
- Regular user is created for testing standard access

⚠️ **What You Should Do:**
1. **Change Default Passwords** - After deployment, change the seeded passwords
2. **Delete Test Users** - Remove admin@example.com and user@example.com from production
3. **Customize Seed Data** - Modify DbInitializer.cs for your production data
4. **Use Environment-Specific Seeding** - Only seed test data in development environments

## Resetting the Database

To clear all data and re-seed from scratch:

```bash
# Drop the database
dotnet ef database drop --force

# Create fresh database with seed data
dotnet run
```

Or in Package Manager Console (Visual Studio):

```powershell
Remove-Migration -Force
Add-Migration InitialCreate
Update-Database
```

## Customizing Seed Data

Edit [Data/DbInitializer.cs](Data/DbInitializer.cs) to:
- Add more products or warehouses
- Change user credentials
- Add different initial orders
- Set different inventory levels

**Example: Add a New Product**

```csharp
var products = new[]
{
    // ... existing products ...
    new Product
    {
        Name = "Keyboard",
        SKU = "KB-001",
        Description = "Mechanical keyboard",
        Price = 149.99m,
        Quantity = 75
    }
};
```

The check `if (context.Users.Any())` ensures that changes to seed data are only applied to fresh databases.

## Troubleshooting

### Seeds Not Being Applied

**Symptom:** Run the app, but no seed data appears

**Solutions:**
1. Check if database already has data (query the Users table)
2. Verify migrations ran successfully: `dotnet ef migrations list`
3. Ensure you're using the default connection string in `appsettings.json`
4. Check application logs for errors during `DbInitializer.Initialize()`

### Duplicate Data on Startup

**Symptom:** Running the app multiple times creates duplicate records

**Solution:** The `if (context.Users.Any())` check prevents duplicates. If duplicates appear:
1. Drop the database: `dotnet ef database drop --force`
2. Run the app again: `dotnet run`

### Foreign Key Constraint Errors

**Symptom:** Error about foreign key constraints during seed

**Solution:** DbInitializer creates data in the correct order:
1. Users first
2. Products
3. Warehouses
4. Inventory (uses ProductId, WarehouseId)
5. Orders (uses ProductId, WarehouseId)
6. Shipments (uses OrderId, WarehouseId)

If you modify the order of seeding, ensure dependencies exist first.

## Next Steps

- Modify seed data for your use case
- Create environment-specific seed data (dev vs. production)
- Implement a seed data API endpoint for resetting test data
- Add more users with different roles
- Seed more realistic business data
