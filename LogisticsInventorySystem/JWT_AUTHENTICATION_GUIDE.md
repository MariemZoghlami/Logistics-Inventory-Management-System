# JWT Authentication & Authorization Guide

This guide explains how to use the JWT-based authentication system in the Logistics & Inventory Management System API.

## Overview

The API now requires **JWT (JSON Web Token) authentication** for all protected endpoints:
- **GET requests** (list/read): Require authentication but any authenticated user can access
- **POST/PUT/DELETE requests** (create/update/delete): Require **Admin role**
- **Login & Register**: No authentication required

## Authentication Architecture

- **JWT Token Service**: Generates secure tokens with configurable expiration (default: 60 minutes)
- **Password Hashing**: Uses PBKDF2 with 10,000 iterations for secure password storage
- **Role-Based Access Control**: Supports multiple roles (e.g., Admin, User)

## Configuration

JWT settings are configured in `appsettings.json`:

```json
"JwtSettings": {
  "SecretKey": "your-super-secret-key-change-this-in-production-min-32-chars-12345678",
  "Issuer": "LogisticsInventorySystem",
  "Audience": "LogisticsInventorySystemUsers",
  "ExpirationMinutes": 60
}
```

⚠️ **IMPORTANT**: Change the `SecretKey` to a strong, unique value in production!

## API Endpoints

### 1. Register a New User

**Endpoint:** `POST /api/auth/register`

**No authentication required**

**Request Body:**
```json
{
  "name": "John Doe",
  "email": "john@example.com",
  "password": "SecurePassword123",
  "role": "User"
}
```

**Response (201 Created):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 60,
  "userId": 1,
  "email": "john@example.com",
  "role": "User"
}
```

**Example with curl:**
```bash
curl -X POST https://localhost:7000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "John Doe",
    "email": "john@example.com",
    "password": "SecurePassword123",
    "role": "User"
  }'
```

### 2. Login

**Endpoint:** `POST /api/auth/login`

**No authentication required**

**Request Body:**
```json
{
  "email": "john@example.com",
  "password": "SecurePassword123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 60,
  "userId": 1,
  "email": "john@example.com",
  "role": "User"
}
```

**Error Responses:**
- `400 Bad Request`: Validation error (missing fields, invalid email)
- `401 Unauthorized`: Invalid email or password

**Example with curl:**
```bash
curl -X POST https://localhost:7000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john@example.com",
    "password": "SecurePassword123"
  }'
```

### 3. Access Protected Endpoints

All other API endpoints require a valid JWT token in the `Authorization` header.

**Header Format:**
```
Authorization: Bearer <token>
```

#### Example: Get All Products (Authenticated User)

```bash
curl -X GET https://localhost:7000/api/products \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

#### Example: Create a Product (Admin Only)

```bash
curl -X POST https://localhost:7000/api/products \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..." \
  -H "Content-Type: application/json" \
  -d '{
    "name": "New Product",
    "sku": "SKU12345",
    "description": "Product description",
    "price": 99.99,
    "quantity": 100
  }'
```

## Complete Testing Workflow

### Step 1: Register an Admin User

```bash
curl -X POST https://localhost:7000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Admin User",
    "email": "admin@example.com",
    "password": "AdminPassword123",
    "role": "Admin"
  }'
```

Save the returned token. Example response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 60,
  "userId": 1,
  "email": "admin@example.com",
  "role": "Admin"
}
```

### Step 2: Create a Product (Admin Only)

```bash
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X POST https://localhost:7000/api/products \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Laptop",
    "sku": "LP001",
    "description": "High-performance laptop",
    "price": 1299.99,
    "quantity": 50
  }'
```

### Step 3: Get All Products (Any Authenticated User)

```bash
curl -X GET https://localhost:7000/api/products \
  -H "Authorization: Bearer $TOKEN"
```

### Step 4: Register a Regular User

```bash
curl -X POST https://localhost:7000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Regular User",
    "email": "user@example.com",
    "password": "UserPassword123",
    "role": "User"
  }'
```

Save the returned token.

### Step 5: Try to Create a Product as Regular User (Should Fail)

```bash
USER_TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl -X POST https://localhost:7000/api/products \
  -H "Authorization: Bearer $USER_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Mouse",
    "sku": "MS001",
    "description": "Wireless mouse",
    "price": 29.99,
    "quantity": 200
  }'
```

**Expected Response (403 Forbidden):**
```
Access denied. Insufficient permissions.
```

## HTTP Status Codes

| Status | Meaning | When It Occurs |
|--------|---------|----------------|
| 200 OK | Success | GET, Login successful |
| 201 Created | Resource created | POST successful |
| 204 No Content | Success (no body) | PUT, DELETE successful |
| 400 Bad Request | Invalid input | Validation errors, malformed JSON |
| 401 Unauthorized | Authentication failed | Missing/expired token, invalid login |
| 403 Forbidden | Authorization failed | Authenticated but insufficient role |
| 404 Not Found | Resource not found | GET by ID, Update/Delete non-existent |
| 500 Internal Server Error | Server error | Unexpected error |

## Error Response Format

**401 Unauthorized (Missing Token):**
```
WWW-Authenticate: Bearer error="invalid_token"
```

**403 Forbidden (Insufficient Role):**
```
HTTP/1.1 403 Forbidden
{"message": "Access denied. Insufficient permissions."}
```

**400 Bad Request (Validation Error):**
```json
{
  "errors": {
    "Email": ["Email format is invalid."],
    "Password": ["Password must be between 6 and 100 characters."]
  }
}
```

## Token Expiration

- Default expiration: **60 minutes**
- After expiration, users must login again to get a new token
- Expired token returns: `401 Unauthorized`

## Protected Endpoints Summary

### Endpoints Requiring Authentication (Any User)

- `GET /api/products`
- `GET /api/products/{id}`
- `GET /api/users`
- `GET /api/users/{id}`
- `GET /api/warehouses`
- `GET /api/warehouses/{id}`
- `GET /api/inventories`
- `GET /api/inventories/{id}`
- `GET /api/orders`
- `GET /api/orders/{id}`
- `GET /api/shipments`
- `GET /api/shipments/{id}`

### Endpoints Requiring Admin Role

- `POST /api/products` - Create product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

- `POST /api/users` - Create user
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user

- `POST /api/warehouses` - Create warehouse
- `PUT /api/warehouses/{id}` - Update warehouse
- `DELETE /api/warehouses/{id}` - Delete warehouse

- `POST /api/inventories` - Create inventory
- `PUT /api/inventories/{id}` - Update inventory
- `DELETE /api/inventories/{id}` - Delete inventory

- `POST /api/orders` - Create order
- `PUT /api/orders/{id}` - Update order
- `DELETE /api/orders/{id}` - Delete order

- `POST /api/shipments` - Create shipment
- `PUT /api/shipments/{id}` - Update shipment
- `DELETE /api/shipments/{id}` - Delete shipment

### Public Endpoints (No Authentication)

- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login user

## Using JWT Tokens with Postman

1. **Register/Login** to get a token
2. In the response, copy the `token` value
3. In your next request:
   - Go to the **Authorization** tab
   - Select **Bearer Token** from the dropdown
   - Paste the token in the **Token** field
4. Send the request - the token will be added to the header automatically

## Security Best Practices

✅ **DO:**
- Change `SecretKey` in production to a strong, random value (min 32 characters)
- Use HTTPS in production to encrypt token transmission
- Store tokens securely on the client (HTTP-only cookies preferred)
- Implement token refresh mechanism for long-lived sessions
- Log authentication attempts
- Monitor for suspicious token usage patterns

❌ **DON'T:**
- Expose secret key in code or version control
- Send tokens in URL parameters
- Use weak passwords
- Share tokens between users
- Store tokens in localStorage without encryption
- Log sensitive data like passwords or tokens

## Troubleshooting

### "Invalid token" Error
- Ensure token is included in the Authorization header
- Check token hasn't expired (default: 60 minutes)
- Verify token format: `Authorization: Bearer <token>`

### "Access denied" Error
- User is authenticated but lacks required role
- Contact admin to update user role
- Only Admin users can create/update/delete resources

### Registration Failed with "Email already registered"
- Email is already in use
- Login with existing account or use different email

## Next Steps

- Implement refresh token mechanism for better security
- Add authentication events logging
- Implement password reset functionality
- Add 2FA (Two-Factor Authentication)
- Implement rate limiting on auth endpoints
