# React Frontend - Quick Start Guide

## 🚀 What's Been Built

Your complete React frontend for the Logistics & Inventory Management System is ready! 

### Technology Stack
- ✨ **React 18** with Hooks and functional components
- ⚡ **Vite** - Lightning-fast development server and builds
- 🧭 **React Router v6** - Modern client-side routing
- 🔌 **Axios** - HTTP client with JWT interceptors
- 🎨 **TailwindCSS** - Beautiful, responsive UI
- 🔐 **JWT Authentication** - Secure API integration

## 📁 Project Structure

```
logistics-frontend/
├── public/
│   └── index.html                # HTML entry point
├── src/
│   ├── components/
│   │   ├── Navbar.jsx            # Navigation menu
│   │   ├── Notification.jsx      # Toast notifications
│   │   ├── Loading.jsx           # Spinners & skeletons
│   │   └── ProtectedRoute.jsx    # Route authentication
│   ├── pages/
│   │   ├── LoginPage.jsx         # Authentication
│   │   ├── Dashboard.jsx         # Home dashboard
│   │   ├── ProductsPage.jsx      # Products CRUD
│   │   ├── OrdersPage.jsx        # Orders CRUD
│   │   ├── WarehousesPage.jsx    # Warehouses CRUD
│   │   ├── InventoryPage.jsx     # Inventory CRUD
│   │   └── ShipmentsPage.jsx     # Shipments CRUD
│   ├── services/
│   │   ├── apiClient.js          # Axios with interceptors
│   │   └── apiService.js         # API endpoints
│   ├── context/
│   │   └── AuthContext.jsx       # JWT auth state
│   ├── utils/
│   │   └── notifications.js      # Helper functions
│   ├── App.jsx                   # Main app component
│   ├── main.jsx                  # React DOM entry
│   └── index.css                 # Global styles
├── .env.local                    # Environment config
├── vite.config.js                # Vite settings
├── tailwind.config.js            # TailwindCSS config
├── postcss.config.js             # PostCSS settings
├── package.json                  # Dependencies
└── README.md                     # Full documentation
```

## 📦 Installation & Setup

### 1. Install Dependencies
```bash
cd logistics-frontend
npm install
```

### 2. Configure Backend URL (if needed)
Edit `.env.local`:
```env
VITE_API_BASE_URL=http://localhost:5103/api
```

### 3. Start Development Server
```bash
npm run dev
```

The app will run at: **http://localhost:5173**

## 🔐 Authentication Flow

1. **Login Page** (`/login`)
   - Enter email and password
   - API calls `POST /api/auth/login`
   - JWT token saved to localStorage
   - Redirects to Dashboard

2. **Protected Routes**
   - All routes except `/login` are protected
   - `ProtectedRoute` component checks for token
   - Automatic redirect to login if no token

3. **JWT Interceptor**
   - Axios automatically adds token to all requests
   - Format: `Authorization: Bearer {token}`
   - Auto-logout on 401 (unauthorized) response

## 📱 Features Overview

### Dashboard (`/dashboard`)
- Welcome message with user info
- Quick access cards to all modules
- Shows user email and role

### Products (`/products`)
- **View**: Table with ID, Name, SKU, Description, Price, Quantity
- **Admin Only**: Add, Edit, Delete buttons
- **Modal Form**: Add/Edit products
- **Error Handling**: Success and error notifications

### Orders (`/orders`)
- **View**: Table with Order #, Customer ID, Date, Total, Status
- **Status Badge**: Color-coded (Pending, Shipped, Delivered, Cancelled)
- **Admin Only**: Create, Update, Delete orders
- **Date Formatting**: Automatic date conversion

### Warehouses (`/warehouses`)
- **View**: Table with Name, Location, Capacity, Manager
- **Admin Only**: Full CRUD operations
- **Form**: Modal for adding/editing

### Inventory (`/inventory`)
- **View**: Product-Warehouse inventory levels
- **Admin Only**: Manage inventory records
- **Tracking**: Last updated dates

### Shipments (`/shipments`)
- **View**: Table with Tracking #, Order ID, Origin, Destination, Status
- **Status Badge**: Color-coded (Pending, In Transit, Delivered, Failed)
- **Admin Only**: CRUD operations
- **Date Range**: Shipped and Estimated Delivery dates

## 🎨 Styling Features

### TailwindCSS
- **Color Scheme**:
  - Primary Blue: `#0ea5e9` to `#0369a1`
  - Accent Purple: `#8b5cf6` to `#7c3aed`
  - Danger Red: `#ef4444`
  - Success Green: `#22c55e`

- **Responsive Design**:
  - Mobile-first approach
  - Breakpoints: `sm`, `md`, `lg`, `xl`
  - Hamburger menu on mobile

- **Components**:
  - Buttons with hover effects
  - Tables with alternating row colors
  - Input fields with focus states
  - Status badges
  - Cards with shadows
  - Spinners and loaders

## 🔌 API Integration

### Authentication
```javascript
POST /api/auth/login
// Body: { email, password }
// Response: { token, id, email, role }
```

### CRUD Endpoints (Protected)
```javascript
GET    /api/{resource}           // Get all
POST   /api/{resource}           // Create
PUT    /api/{resource}/{id}      // Update
DELETE /api/{resource}/{id}      // Delete
```

**Resources**: products, orders, warehouses, inventories, shipments

### Response Handling
The frontend handles multiple response formats:
- Direct arrays: `[{...}, {...}]`
- Object with `data`: `{ data: [{...}] }`
- Object with `$values`: `{ $values: [{...}] }`

## 📝 Key Components

### ProtectedRoute Component
Wraps routes to require authentication:
```jsx
<ProtectedRoute>
  <Dashboard />
</ProtectedRoute>
```

### Notification System
```jsx
const { notifications, addNotification, removeNotification } = useNotification();

addNotification('Success!', 'success');  // or 'error', 'warning'
```

### API Service
```jsx
import { productService } from '@/services/apiService';

const products = await productService.getAll();
await productService.create(productData);
await productService.update(id, productData);
await productService.delete(id);
```

### Auth Context
```jsx
import { useAuth } from '@/context/AuthContext';

const { user, token, login, logout } = useAuth();
```

## 🛠️ Development Workflow

### Add a New Module (e.g., Customers)

1. **Create Page** (`src/pages/CustomersPage.jsx`):
```jsx
import { customerService } from '../services/apiService';

export function CustomersPage() {
  // ... component code
}
```

2. **Add API Service** (in `src/services/apiService.js`):
```javascript
export const customerService = {
  getAll: async () => {
    const response = await apiClient.get('/customers');
    return response.data;
  },
  create: async (data) => {
    const response = await apiClient.post('/customers', data);
    return response.data;
  },
  // ... other methods
};
```

3. **Add Route** (in `src/App.jsx`):
```jsx
<Route
  path="/customers"
  element={
    <ProtectedRoute>
      <CustomersPage />
    </ProtectedRoute>
  }
/>
```

4. **Add Navigation** (in `src/components/Navbar.jsx`):
```jsx
<NavLink to="/customers">Customers</NavLink>
```

## 🐛 Troubleshooting

### Issue: Cannot connect to backend
**Solution**: 
- Verify backend runs on `http://localhost:5103`
- Check `.env.local` has correct `VITE_API_BASE_URL`
- Ensure backend CORS allows `http://localhost:5173`

### Issue: Login fails with 404
**Solution**:
- Confirm login endpoint is `/api/auth/login`
- Check credentials against backend seed data
- Verify backend is running

### Issue: Data not loading
**Solution**:
- Check browser DevTools Network tab
- Verify JWT token in localStorage
- Check console for error messages
- Backend endpoint might return different format

### Issue: CORS error
**Solution**: Backend `Program.cs` should have:
```csharp
app.UseCors(builder => builder
  .AllowAnyOrigin()
  .AllowAnyMethod()
  .AllowAnyHeader());
```

## 📦 Building for Production

```bash
npm run build
npm run preview
```

Creates optimized `dist/` folder ready for deployment.

## 🚀 Next Steps

1. **Start Backend**: `dotnet run` in LogisticsInventorySystem folder
2. **Install Frontend**: `cd logistics-frontend && npm install`
3. **Run Frontend**: `npm run dev`
4. **Access App**: Open `http://localhost:5173`
5. **Login**: Use your backend credentials
6. **Explore**: Navigate all modules using the menu

## 📚 Additional Resources

- [React Documentation](https://react.dev)
- [React Router](https://reactrouter.com)
- [Axios Documentation](https://axios-http.com)
- [TailwindCSS Documentation](https://tailwindcss.com)
- [Vite Documentation](https://vitejs.dev)

## ✅ Completed Features

- ✅ React 18 setup with Vite
- ✅ JWT authentication with localStorage
- ✅ Protected routes
- ✅ All 6 main pages (Dashboard + 5 modules)
- ✅ CRUD operations for all entities
- ✅ Admin-only edit/delete
- ✅ Responsive design
- ✅ TailwindCSS styling
- ✅ Error handling and notifications
- ✅ API interceptors for JWT
- ✅ Loading states
- ✅ Confirmation dialogs
- ✅ Status badges
- ✅ Mobile navigation menu

## 🎯 You're All Set!

Your React frontend is complete and ready to use. Follow the installation steps above and start managing your logistics and inventory system!

Need help? Check the detailed README.md and SETUP.md files in the logistics-frontend folder.

Happy coding! 🎉
