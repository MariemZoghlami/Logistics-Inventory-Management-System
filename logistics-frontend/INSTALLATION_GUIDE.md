# Frontend Installation & Configuration Guide

## Prerequisites

Before running the frontend, ensure:

1. **Node.js & npm** installed (version 16 or higher)
   - Check: `node --version` and `npm --version`
   - Download from: https://nodejs.org

2. **Backend API running**
   - Backend should be running on `http://localhost:5103`
   - Start with: `dotnet run` in the LogisticsInventorySystem folder

3. **Valid backend credentials**
   - Email: Check your backend seed data
   - Password: Check your backend seed data

## Step-by-Step Installation

### Step 1: Navigate to Frontend Folder

```bash
cd "Logistics & Inventory Management System project/logistics-frontend"
```

Or on Windows:
```bash
cd "C:\Users\YourName\Desktop\Logistics & Inventory Management System project\logistics-frontend"
```

### Step 2: Install Dependencies

```bash
npm install
```

This will install:
- react (18.2.0)
- react-dom (18.2.0)
- react-router-dom (6.20.0)
- axios (1.6.0)
- tailwindcss (3.3.0)
- @headlessui/react (1.7.16)
- vite (5.0.0)

**Installation may take 2-5 minutes** ☕

### Step 3: Configure Environment (Optional)

The `.env.local` file is already created with the default backend URL.

If your backend runs on a different URL, edit `.env.local`:

```env
VITE_API_BASE_URL=http://your-backend-url:port/api
```

**Default**: `http://localhost:5103/api`

### Step 4: Start Development Server

```bash
npm run dev
```

You should see:
```
  VITE v5.0.0  ready in 123 ms

  ➜  Local:   http://localhost:5173/
  ➜  press h to show help
```

**The app is now running!** 🎉

### Step 5: Access the Application

Open your browser and go to:
```
http://localhost:5173
```

You should see the **Login Page**.

## Login Instructions

### Default Login
Use the credentials from your backend seed data:

**Example:**
- Email: `admin@example.com`
- Password: (Check your backend DbInitializer.cs or SEED_DATA_GUIDE.md)

### If Login Fails

**Error: "Invalid credentials"**
- Double-check email and password
- Verify user exists in backend database
- Check backend is running (`dotnet run`)

**Error: "Connection refused"**
- Backend is not running
- Start backend: `dotnet run` in LogisticsInventorySystem folder
- Check backend port is 5103

**Error: "CORS error"**
- Backend needs CORS enabled
- See Backend Configuration section below

## Backend Configuration

### CORS Setup (Required for Frontend)

Ensure your backend `Program.cs` has CORS enabled. Add this **before** `app.UseSerialization()`:

```csharp
// Add CORS
app.UseCors(builder => builder
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());
```

Or for specific origin:

```csharp
app.UseCors(builder => builder
    .WithOrigins("http://localhost:5173")
    .AllowAnyMethod()
    .AllowAnyHeader());
```

### Login Endpoint Response

Your `/api/auth/login` endpoint should return:

```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "id": 1,
  "email": "admin@example.com",
  "role": "Admin"
}
```

**Or** (alternative format):

```json
{
  "jwtToken": "eyJhbGciOiJIUzI1NiIs...",
  "id": 1,
  "email": "admin@example.com",
  "role": "Admin"
}
```

The frontend will automatically detect either format.

### API Endpoints

Your backend must have these endpoints:

#### Authentication
```
POST /api/auth/login
```

#### Products (Protected)
```
GET    /api/products
POST   /api/products
PUT    /api/products/{id}
DELETE /api/products/{id}
```

#### Orders (Protected)
```
GET    /api/orders
POST   /api/orders
PUT    /api/orders/{id}
DELETE /api/orders/{id}
```

#### Warehouses (Protected)
```
GET    /api/warehouses
POST   /api/warehouses
PUT    /api/warehouses/{id}
DELETE /api/warehouses/{id}
```

#### Inventories (Protected)
```
GET    /api/inventories
POST   /api/inventories
PUT    /api/inventories/{id}
DELETE /api/inventories/{id}
```

#### Shipments (Protected)
```
GET    /api/shipments
POST   /api/shipments
PUT    /api/shipments/{id}
DELETE /api/shipments/{id}
```

## Troubleshooting Guide

### 1. npm install fails

**Error**: `npm ERR! code ERESOLVE unable to resolve dependency tree`

**Solution**:
```bash
npm install --legacy-peer-deps
```

Or delete `node_modules` and `package-lock.json`:
```bash
rm -r node_modules package-lock.json
npm install
```

### 2. Port 5173 already in use

**Error**: `EADDRINUSE: address already in use :::5173`

**Solution**: Kill the process using that port or run on a different port:
```bash
npm run dev -- --port 5174
```

### 3. Backend not accessible

**Error**: `GET http://localhost:5103/api/... failed`

**Solution**:
1. Verify backend is running: `dotnet run`
2. Test backend directly: Open `http://localhost:5103/api/products` in browser
3. Check firewall/antivirus isn't blocking connection
4. Verify `.env.local` has correct API URL

### 4. Login page but can't login

**Error**: 401 Unauthorized or "Invalid credentials"

**Solution**:
1. Check backend credentials (email/password)
2. Look at backend logs for errors
3. Verify user exists in database
4. Check JWT token generation in backend
5. Open browser DevTools → Network tab → check `/api/auth/login` response

### 5. 401 Unauthorized on other pages

**Error**: Redirect to login page on products/orders/etc.

**Solution**:
1. Token may be expired - logout and login again
2. Token might not be saving properly
3. Backend might not be returning token correctly
4. Check browser DevTools → Application → LocalStorage for `authToken`

### 6. CORS errors in console

**Error**: `Access to XMLHttpRequest at 'http://localhost:5103/...' blocked by CORS`

**Solution**: Add CORS to backend `Program.cs`:

```csharp
// Add after app.CreateBuilder()
var builder = WebApplicationBuilder.CreateBuilder(args);
var app = builder.Build();

// Add CORS BEFORE UseRouting
app.UseCors(builder => builder
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

app.UseRouting();
```

### 7. Data not loading on pages

**Error**: "Loading..." spinner keeps spinning

**Solution**:
1. Check Network tab in DevTools
2. Look for API error responses (404, 500)
3. Check backend logs
4. Verify JWT token is valid
5. Endpoints might return data in different format - try adjusting backend response

## Debugging Tips

### Use Browser DevTools

1. **Open DevTools**: Press `F12` or right-click → Inspect
2. **Network Tab**: 
   - See all API requests
   - Check response status (200 = OK, 401 = Unauthorized, 404 = Not Found, 500 = Server Error)
   - View response bodies
3. **Console Tab**:
   - See JavaScript errors
   - Check error messages
4. **Application Tab** → **Storage** → **Local Storage**:
   - Verify `authToken` is saved after login
   - Check `user` object

### Check Backend Logs

1. Look at backend console output when running `dotnet run`
2. Check for database errors
3. Verify API endpoints are being called

### Verify Database

1. Connect to your SQL Server database
2. Check users table exists with seed data
3. Verify products, orders, etc. have data

## Environment Variables

### .env.local

```env
# Backend API URL
VITE_API_BASE_URL=http://localhost:5103/api
```

### Available Variables (for future use)

```env
# Authentication
VITE_API_BASE_URL=http://localhost:5103/api
VITE_JWT_STORAGE_KEY=authToken

# Development
VITE_DEBUG=false
```

## Production Build

### Build for Production

```bash
npm run build
```

This creates an optimized `dist/` folder (~300KB).

### Preview Build

```bash
npm run preview
```

### Deploy

Upload the `dist/` folder to your hosting service:
- Netlify
- Vercel
- AWS S3
- GitHub Pages
- Traditional web server

**Before deploying**, make sure to:
1. Update `VITE_API_BASE_URL` in `.env.production`
2. Update backend URL to production URL
3. Ensure backend has CORS configured for production domain

## Common Errors & Solutions

| Error | Cause | Solution |
|-------|-------|----------|
| `Cannot GET /api/products` | Backend endpoint doesn't exist | Create the endpoint in backend |
| `401 Unauthorized` | Token invalid or expired | Login again |
| `Cannot find module 'react'` | Dependencies not installed | Run `npm install` |
| `Port 5173 already in use` | Another process using port | Change port or kill process |
| `CORS error` | Backend doesn't allow frontend URL | Add CORS to backend |
| `Blank page` | JS error | Check console in DevTools |
| `Cannot connect to localhost:5103` | Backend not running | Start backend with `dotnet run` |

## Performance Tips

1. **Use Chrome DevTools** for debugging
2. **Clear cache** if seeing old data: `Ctrl+Shift+Delete`
3. **Check console** first when anything goes wrong
4. **Network tab** shows all API calls and responses
5. **Redux DevTools** can help with state debugging if needed

## Getting Help

1. **Check README.md** for full documentation
2. **Check QUICK_START.md** for feature overview
3. **Check console errors** first
4. **Check Network tab** for API failures
5. **Verify backend is running** and accessible

## Next Steps

1. ✅ Install dependencies: `npm install`
2. ✅ Start frontend: `npm run dev`
3. ✅ Start backend: `dotnet run`
4. ✅ Login with credentials
5. ✅ Explore all modules
6. ✅ Test CRUD operations
7. ✅ Build for production when ready

Enjoy using your Logistics & Inventory Management System! 🚀
