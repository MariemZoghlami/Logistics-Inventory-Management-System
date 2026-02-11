using LogisticsInventorySystem.Models;
using LogisticsInventorySystem.Services;
using Microsoft.EntityFrameworkCore;

namespace LogisticsInventorySystem.Data
{
    /// <summary>
    /// Database initializer that seeds initial data if the database is empty.
    /// </summary>
    public static class DbInitializer
    {
        /// <summary>
        /// Seeds the database with initial data if it doesn't already exist.
        /// </summary>
        /// <param name="context">Application database context.</param>
        public static void Initialize(ApplicationDbContext context)
        {
            // Ensure database is created
            context.Database.Migrate();

            // Check if database already has data
            if (context.Users.Any())
            {
                return; // Database is already seeded
            }

            // Create password hash service
            var passwordHashService = new PasswordHashService();

            // Seed Users
            var users = new[]
            {
                new User
                {
                    Name = "Admin User",
                    Email = "admin@example.com",
                    PasswordHash = passwordHashService.HashPassword("Admin@123"),
                    Role = "Admin"
                },
                new User
                {
                    Name = "Regular User",
                    Email = "user@example.com",
                    PasswordHash = passwordHashService.HashPassword("User@123"),
                    Role = "User"
                }
            };

            context.Users.AddRange(users);
            context.SaveChanges();

            // Seed Products
            var products = new[]
            {
                new Product
                {
                    Name = "Laptop",
                    SKU = "LAPTOP-001",
                    Description = "High-performance laptop for professionals",
                    Price = 1299.99m,
                    Quantity = 50
                },
                new Product
                {
                    Name = "Mouse",
                    SKU = "MOUSE-001",
                    Description = "Wireless ergonomic mouse",
                    Price = 19.99m,
                    Quantity = 200
                }
            };

            context.Products.AddRange(products);
            context.SaveChanges();

            // Seed Warehouses
            var warehouses = new[]
            {
                new Warehouse
                {
                    Name = "Main Warehouse",
                    Location = "New York"
                },
                new Warehouse
                {
                    Name = "Secondary Warehouse",
                    Location = "Los Angeles"
                }
            };

            context.Warehouses.AddRange(warehouses);
            context.SaveChanges();

            // Get the seeded products and warehouses for relationships
            var laptop = context.Products.FirstOrDefault(p => p.SKU == "LAPTOP-001");
            var mouse = context.Products.FirstOrDefault(p => p.SKU == "MOUSE-001");
            var mainWarehouse = context.Warehouses.FirstOrDefault(w => w.Location == "New York");
            var secondaryWarehouse = context.Warehouses.FirstOrDefault(w => w.Location == "Los Angeles");

            if (laptop == null || mouse == null || mainWarehouse == null || secondaryWarehouse == null)
            {
                throw new InvalidOperationException("Failed to seed initial data: one or more entities were not created properly.");
            }

            // Seed Inventory
            var inventories = new[]
            {
                new Inventory
                {
                    ProductId = laptop.Id,
                    WarehouseId = mainWarehouse.Id,
                    Quantity = 50
                },
                new Inventory
                {
                    ProductId = mouse.Id,
                    WarehouseId = secondaryWarehouse.Id,
                    Quantity = 200
                }
            };

            context.Inventory.AddRange(inventories);
            context.SaveChanges();

            // Seed Orders
            var today = DateTime.UtcNow;
            var orders = new[]
            {
                new Order
                {
                    ProductId = laptop.Id,
                    WarehouseId = mainWarehouse.Id,
                    Quantity = 10,
                    Status = "Pending",
                    OrderDate = today
                },
                new Order
                {
                    ProductId = mouse.Id,
                    WarehouseId = secondaryWarehouse.Id,
                    Quantity = 20,
                    Status = "Shipped",
                    OrderDate = today
                }
            };

            context.Orders.AddRange(orders);
            context.SaveChanges();

            // Get the seeded orders
            var order1 = context.Orders
                .Where(o => o.ProductId == laptop.Id && o.WarehouseId == mainWarehouse.Id)
                .FirstOrDefault();

            var order2 = context.Orders
                .Where(o => o.ProductId == mouse.Id && o.WarehouseId == secondaryWarehouse.Id)
                .FirstOrDefault();

            if (order1 == null || order2 == null)
            {
                throw new InvalidOperationException("Failed to seed initial data: orders were not created properly.");
            }

            // Seed Shipments
            var shipments = new[]
            {
                new Shipment
                {
                    OrderId = order1.Id,
                    ShippedFromWarehouseId = mainWarehouse.Id,
                    ShippedTo = "New York Distribution Center",
                    Status = "In Transit"
                },
                new Shipment
                {
                    OrderId = order2.Id,
                    ShippedFromWarehouseId = secondaryWarehouse.Id,
                    ShippedTo = "Los Angeles Distribution Center",
                    Status = "In Transit"
                }
            };

            context.Shipments.AddRange(shipments);
            context.SaveChanges();
        }
    }
}
