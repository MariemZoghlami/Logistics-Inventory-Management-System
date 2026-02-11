# API Testing Guide

This guide contains curl examples for testing all API endpoints. You can use these directly in a terminal or import them into Postman.

**Base URL:** `http://localhost:5000`

---

## Products Endpoints

### GET All Products
```bash
curl -X GET "http://localhost:5000/api/products" \
  -H "Content-Type: application/json"
```

### GET Product by ID
```bash
curl -X GET "http://localhost:5000/api/products/1" \
  -H "Content-Type: application/json"
```

### GET Product by ID - 404
```bash
curl -X GET "http://localhost:5000/api/products/999" \
  -H "Content-Type: application/json"
```

### POST Create Product
```bash
curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Laptop",
    "sku": "LAPTOP-001",
    "description": "High-performance laptop",
    "price": 1299.99,
    "quantity": 50
  }'
```

### POST Create Product - Validation Error (Missing Name)
```bash
curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "sku": "LAPTOP-001",
    "price": 1299.99,
    "quantity": 50
  }'
```

### POST Create Product - Validation Error (Invalid Price)
```bash
curl -X POST "http://localhost:5000/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Laptop",
    "sku": "LAPTOP-001",
    "price": -100,
    "quantity": 50
  }'
```

### PUT Update Product
```bash
curl -X PUT "http://localhost:5000/api/products/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "Gaming Laptop",
    "sku": "LAPTOP-002",
    "description": "Updated description",
    "price": 1599.99,
    "quantity": 30
  }'
```

### PUT Update Product - 404
```bash
curl -X PUT "http://localhost:5000/api/products/999" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 999,
    "name": "Product",
    "sku": "SKU",
    "price": 100,
    "quantity": 10
  }'
```

### PUT Update Product - ID Mismatch
```bash
curl -X PUT "http://localhost:5000/api/products/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 2,
    "name": "Product",
    "sku": "SKU",
    "price": 100,
    "quantity": 10
  }'
```

### DELETE Product
```bash
curl -X DELETE "http://localhost:5000/api/products/1"
```

### DELETE Product - 404
```bash
curl -X DELETE "http://localhost:5000/api/products/999"
```

---

## Users Endpoints

### GET All Users
```bash
curl -X GET "http://localhost:5000/api/users" \
  -H "Content-Type: application/json"
```

### GET User by ID
```bash
curl -X GET "http://localhost:5000/api/users/1" \
  -H "Content-Type: application/json"
```

### POST Create User
```bash
curl -X POST "http://localhost:5000/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "john@example.com",
    "passwordHash": "hashed_password_123",
    "role": "Manager"
  }'
```

### POST Create User - Invalid Email
```bash
curl -X POST "http://localhost:5000/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "invalid-email",
    "passwordHash": "password123",
    "role": "Operator"
  }'
```

### POST Create User - Missing Required Field
```bash
curl -X POST "http://localhost:5000/api/users" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "john@example.com"
  }'
```

### PUT Update User
```bash
curl -X PUT "http://localhost:5000/api/users/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "Jane Doe",
    "email": "jane@example.com",
    "passwordHash": "new_hashed_password",
    "role": "Manager"
  }'
```

### DELETE User
```bash
curl -X DELETE "http://localhost:5000/api/users/1"
```

---

## Warehouses Endpoints

### GET All Warehouses
```bash
curl -X GET "http://localhost:5000/api/warehouses" \
  -H "Content-Type: application/json"
```

### GET Warehouse by ID
```bash
curl -X GET "http://localhost:5000/api/warehouses/1" \
  -H "Content-Type: application/json"
```

### POST Create Warehouse
```bash
curl -X POST "http://localhost:5000/api/warehouses" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Main Warehouse",
    "location": "New York, NY"
  }'
```

### POST Create Warehouse - Missing Location
```bash
curl -X POST "http://localhost:5000/api/warehouses" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Warehouse"
  }'
```

### PUT Update Warehouse
```bash
curl -X PUT "http://localhost:5000/api/warehouses/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "name": "Secondary Warehouse",
    "location": "Los Angeles, CA"
  }'
```

### DELETE Warehouse
```bash
curl -X DELETE "http://localhost:5000/api/warehouses/1"
```

---

## Inventory Endpoints

### GET All Inventories
```bash
curl -X GET "http://localhost:5000/api/inventories" \
  -H "Content-Type: application/json"
```

### GET Inventory by ID
```bash
curl -X GET "http://localhost:5000/api/inventories/1" \
  -H "Content-Type: application/json"
```

### POST Create Inventory
```bash
curl -X POST "http://localhost:5000/api/inventories" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": 1,
    "warehouseId": 1,
    "quantity": 100
  }'
```

### POST Create Inventory - Invalid Product ID
```bash
curl -X POST "http://localhost:5000/api/inventories" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": 999,
    "warehouseId": 1,
    "quantity": 100
  }'
```

### POST Create Inventory - Invalid Warehouse ID
```bash
curl -X POST "http://localhost:5000/api/inventories" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": 1,
    "warehouseId": 999,
    "quantity": 100
  }'
```

### PUT Update Inventory
```bash
curl -X PUT "http://localhost:5000/api/inventories/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "productId": 1,
    "warehouseId": 1,
    "quantity": 150
  }'
```

### DELETE Inventory
```bash
curl -X DELETE "http://localhost:5000/api/inventories/1"
```

---

## Orders Endpoints

### GET All Orders
```bash
curl -X GET "http://localhost:5000/api/orders" \
  -H "Content-Type: application/json"
```

### GET Order by ID
```bash
curl -X GET "http://localhost:5000/api/orders/1" \
  -H "Content-Type: application/json"
```

### POST Create Order
```bash
curl -X POST "http://localhost:5000/api/orders" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": 1,
    "warehouseId": 1,
    "quantity": 25,
    "status": "Pending",
    "orderDate": "2026-02-09T10:30:00Z"
  }'
```

### POST Create Order - Invalid Quantity
```bash
curl -X POST "http://localhost:5000/api/orders" \
  -H "Content-Type: application/json" \
  -d '{
    "productId": 1,
    "warehouseId": 1,
    "quantity": 0,
    "status": "Pending",
    "orderDate": "2026-02-09T10:30:00Z"
  }'
```

### PUT Update Order
```bash
curl -X PUT "http://localhost:5000/api/orders/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "productId": 1,
    "warehouseId": 1,
    "quantity": 30,
    "status": "Shipped",
    "orderDate": "2026-02-09T10:30:00Z"
  }'
```

### DELETE Order
```bash
curl -X DELETE "http://localhost:5000/api/orders/1"
```

---

## Shipments Endpoints

### GET All Shipments
```bash
curl -X GET "http://localhost:5000/api/shipments" \
  -H "Content-Type: application/json"
```

### GET Shipment by ID
```bash
curl -X GET "http://localhost:5000/api/shipments/1" \
  -H "Content-Type: application/json"
```

### POST Create Shipment
```bash
curl -X POST "http://localhost:5000/api/shipments" \
  -H "Content-Type: application/json" \
  -d '{
    "orderId": 1,
    "shippedFromWarehouseId": 1,
    "shippedTo": "123 Main St, Chicago, IL",
    "status": "In Transit"
  }'
```

### POST Create Shipment - Invalid Order ID
```bash
curl -X POST "http://localhost:5000/api/shipments" \
  -H "Content-Type: application/json" \
  -d '{
    "orderId": 999,
    "shippedFromWarehouseId": 1,
    "shippedTo": "123 Main St, Chicago, IL",
    "status": "In Transit"
  }'
```

### POST Create Shipment - Invalid Warehouse ID
```bash
curl -X POST "http://localhost:5000/api/shipments" \
  -H "Content-Type: application/json" \
  -d '{
    "orderId": 1,
    "shippedFromWarehouseId": 999,
    "shippedTo": "123 Main St, Chicago, IL",
    "status": "In Transit"
  }'
```

### PUT Update Shipment
```bash
curl -X PUT "http://localhost:5000/api/shipments/1" \
  -H "Content-Type: application/json" \
  -d '{
    "id": 1,
    "orderId": 1,
    "shippedFromWarehouseId": 1,
    "shippedTo": "123 Main St, Chicago, IL",
    "status": "Delivered"
  }'
```

### DELETE Shipment
```bash
curl -X DELETE "http://localhost:5000/api/shipments/1"
```

---

## Testing Workflow

1. **Create Test Data** (recommended order):
   - Create 2-3 Products
   - Create 2-3 Warehouses
   - Create Inventory entries linking Products and Warehouses
   - Create Orders
   - Create Shipments for Orders

2. **Verify 200 OK Responses** for GET requests

3. **Test Validation Errors** (400 Bad Request):
   - Missing required fields
   - Invalid formats (email, ranges)
   - ID mismatches in PUT requests

4. **Test 404 Errors** for GET/PUT/DELETE with non-existent IDs

5. **Test Cascade Delete Protection** 
   - Try to delete a Warehouse after creating Shipments (Restrict delete behavior)

## Postman Import

To import these as a Postman collection, you can:
1. Create a new collection in Postman
2. Add requests manually using the curl examples above
3. Or copy the curl format directly into Postman (it supports curl import)

Alternatively, export this as a Postman collection JSON file when testing is complete.
