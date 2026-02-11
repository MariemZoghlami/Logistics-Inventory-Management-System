# Setup Instructions for React Frontend

## Quick Start

### Step 1: Install Dependencies

Navigate to the `logistics-frontend` folder and run:

```bash
cd logistics-frontend
npm install
```

This will install all required packages:
- React 18
- React Router v6
- Axios
- TailwindCSS
- Vite

### Step 2: Configure Environment

The `.env.local` file is already configured with the default backend API URL:

```env
VITE_API_BASE_URL=http://localhost:5103/api
```

If your backend runs on a different port, update this value.

### Step 3: Start the Development Server

```bash
npm run dev
```

The app will start on `http://localhost:5173`

### Step 4: Login

Use the same credentials from your backend:
- Email: `admin@example.com` (or your seeded user)
- Password: (from your backend seed data)

## Folder Structure

```
logistics-frontend/
├── public/              # Static files
├── src/
│   ├── components/      # Reusable UI components
│   ├── pages/           # Page components
│   ├── services/        # API call services
│   ├── context/         # React Context (Auth)
│   ├── utils/           # Utility functions
│   ├── App.jsx          # Main app component
│   ├── main.jsx         # Entry point
│   └── index.css        # Global styles
├── .env.local           # Environment variables
├── vite.config.js       # Vite configuration
├── tailwind.config.js   # TailwindCSS configuration
└── package.json         # Dependencies
```

## Features Implemented

### Authentication
- ✅ JWT-based login
- ✅ Token stored in localStorage
- ✅ Auto-logout on token expiration
- ✅ Protected routes

### Dashboard
- ✅ Welcome message with user profile
- ✅ Quick navigation to all modules
- ✅ Role-based display

### CRUD Operations
- ✅ Products - View, Add, Edit, Delete (Admin)
- ✅ Orders - View, Add, Edit, Delete (Admin)
- ✅ Warehouses - View, Add, Edit, Delete (Admin)
- ✅ Inventory - View, Add, Edit, Delete (Admin)
- ✅ Shipments - View, Add, Edit, Delete (Admin)

### UI/UX
- ✅ Responsive design for all screen sizes
- ✅ Loading spinners
- ✅ Error notifications
- ✅ Success confirmations
- ✅ Modal forms for Add/Edit
- ✅ Status badges for orders and shipments
- ✅ Navigation menu with mobile support

## Important Notes

### Backend Requirements

1. **CORS Configuration**: Ensure your backend allows requests from `http://localhost:5173` during development.

2. **JWT Token Response**: The login endpoint should return:
```json
{
  "token": "your-jwt-token",
  "id": "user-id",
  "email": "user@example.com",
  "role": "Admin"
}
```

Or:
```json
{
  "jwtToken": "your-jwt-token",
  "id": "user-id",
  "email": "user@example.com",
  "role": "Admin"
}
```

3. **API Response Format**: The frontend expects either:
- Direct array: `[{...}, {...}]`
- Object with data property: `{ "data": [{...}, {...}] }`
- Object with $values property: `{ "$values": [{...}, {...}] }`

### Customization

#### Change API Base URL
Edit `.env.local`:
```env
VITE_API_BASE_URL=http://your-api-url/api
```

#### Change Color Scheme
Edit `tailwind.config.js`:
```javascript
theme: {
  extend: {
    colors: {
      primary: {
        600: '#your-color',
      },
    },
  },
}
```

#### Add More Modules
1. Create page in `src/pages/YourPage.jsx`
2. Add service in `src/services/apiService.js`
3. Add route in `src/App.jsx`
4. Add link in `src/components/Navbar.jsx`

## Building for Production

```bash
npm run build
```

The app will be compiled to the `dist/` folder. Deploy this folder to your hosting service.

## Troubleshooting

### Issue: "Cannot GET /api/..."
**Solution**: Ensure backend API is running and CORS is enabled.

### Issue: Login fails
**Solution**: 
- Check backend credentials
- Verify `VITE_API_BASE_URL` is correct
- Check browser console for detailed error

### Issue: "401 Unauthorized"
**Solution**: 
- Token may be expired
- Clear localStorage and login again
- Check token format in browser DevTools

### Issue: "Network error"
**Solution**:
- Verify backend is running on correct port (5103)
- Check firewall/antivirus blocking connections
- Try `http://localhost:5103` directly in browser

## Development Workflow

1. **Backend first**: Ensure backend API is running
2. **Start frontend**: `npm run dev`
3. **Test API calls**: Use browser DevTools Network tab
4. **Debug**: Check console logs and backend logs
5. **Build**: `npm run build` when ready for production

## Next Steps

1. Start the backend: `dotnet run` in the LogisticsInventorySystem folder
2. Start the frontend: `npm run dev` in the logistics-frontend folder
3. Open `http://localhost:5173` in your browser
4. Login with your credentials
5. Explore all the modules and features

Enjoy! 🚀
