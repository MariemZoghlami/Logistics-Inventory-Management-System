# Logistics & Inventory Management - React Frontend

A modern React frontend for the Logistics & Inventory Management System built with:

- **React 18** - UI library
- **Vite** - Fast build tool and dev server
- **React Router v6** - Client-side routing
- **Axios** - HTTP client for API calls
- **TailwindCSS** - Utility-first CSS framework
- **JWT Authentication** - Secure API access

## Prerequisites

- Node.js 16+ and npm or yarn
- The backend API running on `http://localhost:5103`

## Installation

1. Navigate to the project directory:
```bash
cd logistics-frontend
```

2. Install dependencies:
```bash
npm install
```

3. Create `.env.local` file (already created with defaults):
```bash
VITE_API_BASE_URL=http://localhost:5103/api
```

## Development

Start the development server:
```bash
npm run dev
```

The app will be available at `http://localhost:5173`

## Building for Production

```bash
npm run build
```

Preview the build:
```bash
npm run preview
```

## Project Structure

```
src/
├── components/          # Reusable components
│   ├── Navbar.jsx      # Navigation bar
│   ├── Notification.jsx # Notification system
│   ├── Loading.jsx     # Loading spinners
│   └── ProtectedRoute.jsx # Route protection
├── pages/              # Page components
│   ├── LoginPage.jsx
│   ├── Dashboard.jsx
│   ├── ProductsPage.jsx
│   ├── OrdersPage.jsx
│   ├── WarehousesPage.jsx
│   ├── InventoryPage.jsx
│   └── ShipmentsPage.jsx
├── services/           # API services
│   ├── apiClient.js    # Axios instance with interceptors
│   └── apiService.js   # API call functions
├── context/            # React Context
│   └── AuthContext.jsx # Authentication state
├── utils/              # Utility functions
│   └── notifications.js
├── App.jsx             # Main app component
├── main.jsx            # Entry point
└── index.css           # Global styles
```

## Features

### 1. Authentication
- Login with email and password
- JWT token stored in localStorage
- Auto-logout on 401 response
- Protected routes

### 2. Dashboard
- Welcome message with user info
- Quick access cards to all modules
- Role-based interface

### 3. Products Management
- View all products in table format
- Add/Edit/Delete products (Admin only)
- Display: ID, Name, SKU, Description, Price, Quantity

### 4. Orders Management
- View all orders
- Add/Edit/Delete orders (Admin only)
- Order status tracking (Pending, Shipped, Delivered, Cancelled)

### 5. Warehouses Management
- View all warehouses
- Add/Edit/Delete warehouses (Admin only)
- Track warehouse capacity and manager info

### 6. Inventory Management
- View inventory levels
- Add/Edit/Delete inventory records (Admin only)
- Track product-warehouse combinations

### 7. Shipments Management
- View all shipments
- Add/Edit/Delete shipments (Admin only)
- Track shipment status (Pending, In Transit, Delivered, Failed)

## API Integration

The frontend connects to the backend API at:
- Base URL: `http://localhost:5103/api`

### Authentication Endpoint
- **POST** `/api/auth/login` - Login with email/password

### Protected Endpoints (require JWT token)
- **GET** `/api/products` - Get all products
- **POST** `/api/products` - Create product
- **PUT** `/api/products/{id}` - Update product
- **DELETE** `/api/products/{id}` - Delete product

- **GET** `/api/orders` - Get all orders
- **POST** `/api/orders` - Create order
- **PUT** `/api/orders/{id}` - Update order
- **DELETE** `/api/orders/{id}` - Delete order

- **GET** `/api/warehouses` - Get all warehouses
- **POST** `/api/warehouses` - Create warehouse
- **PUT** `/api/warehouses/{id}` - Update warehouse
- **DELETE** `/api/warehouses/{id}` - Delete warehouse

- **GET** `/api/inventories` - Get all inventory
- **POST** `/api/inventories` - Create inventory
- **PUT** `/api/inventories/{id}` - Update inventory
- **DELETE** `/api/inventories/{id}` - Delete inventory

- **GET** `/api/shipments` - Get all shipments
- **POST** `/api/shipments` - Create shipment
- **PUT** `/api/shipments/{id}` - Update shipment
- **DELETE** `/api/shipments/{id}` - Delete shipment

## JWT Token Handling

JWT tokens are:
- Automatically added to all API requests via Axios interceptor
- Stored in localStorage
- Sent in `Authorization: Bearer {token}` header
- Automatically cleared on 401 response

## Error Handling

- API errors are displayed as notifications
- Failed requests return user-friendly error messages
- Form validation before submission
- Confirmation dialogs for destructive actions

## Styling

The project uses **TailwindCSS** for styling. Key features:

- Responsive design (mobile-first approach)
- Color scheme: Blue primary colors, with accent purple
- Modern UI components with hover effects
- Loading states and spinners
- Notification badges and status indicators

## Development Tips

### Adding a New Page

1. Create a new component in `src/pages/`
2. Import the API service from `src/services/apiService.js`
3. Use `useAuth()` for current user info
4. Use `useNotification()` for notifications
5. Wrap in `ProtectedRoute` in `App.jsx`

### Adding a New API Service

1. Add functions in `src/services/apiService.js`
2. Use `apiClient` which handles JWT automatically
3. Return response data

### Example:
```javascript
export const myService = {
  getAll: async () => {
    const response = await apiClient.get('/my-endpoint');
    return response.data;
  },
};
```

## Troubleshooting

### CORS Issues
- Make sure backend is running on `http://localhost:5103`
- Backend should have CORS enabled for `http://localhost:5173`

### Login Not Working
- Verify backend credentials in backend seed data
- Check `VITE_API_BASE_URL` in `.env.local`
- Open browser DevTools and check Network tab

### Data Not Loading
- Check if JWT token is present in localStorage
- Verify backend API endpoints match the service calls
- Check browser console for error messages

## License

MIT
