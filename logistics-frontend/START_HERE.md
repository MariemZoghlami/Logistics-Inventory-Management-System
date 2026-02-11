# 🚀 React Frontend - Logistics & Inventory Management System

## Welcome! 👋

Your complete React frontend is ready to use! This folder contains a fully functional web application that connects to your ASP.NET Core backend.

## ⚡ Quick Start (5 minutes)

### 1. Install Dependencies
```bash
npm install
```

### 2. Start Development Server
```bash
npm run dev
```

### 3. Open in Browser
```
http://localhost:5173
```

### 4. Login
Use your backend credentials (check backend SEED_DATA_GUIDE.md)

**That's it!** 🎉

## 📚 Documentation Files

Read these in order:

1. **QUICK_START.md** - Feature overview and project structure
2. **INSTALLATION_GUIDE.md** - Detailed setup & troubleshooting
3. **README.md** - Complete API & feature documentation
4. **FILE_STRUCTURE.md** - Detailed file reference
5. **SETUP.md** - Advanced configuration options

## ✨ What's Included

### Authentication 🔐
- JWT-based login
- Secure token storage
- Protected routes
- Auto-logout

### Dashboard 📊
- Welcome screen
- Quick module access
- User information

### Data Management 📋
- **Products**: View, Create, Edit, Delete
- **Orders**: Full order management
- **Warehouses**: Location management
- **Inventory**: Stock tracking
- **Shipments**: Delivery tracking

### Modern UI 🎨
- Responsive design (desktop, tablet, mobile)
- TailwindCSS styling
- Loading states
- Error notifications
- Status indicators

### Developer Experience 👨‍💻
- Vite (fast build tool)
- React Router (modern routing)
- Axios (HTTP client)
- Reusable components
- Clean code structure

## 🔧 Tech Stack

| Technology | Purpose | Version |
|-----------|---------|---------|
| React | UI Framework | 18.2.0 |
| Vite | Build Tool | 5.0.0 |
| React Router | Routing | 6.20.0 |
| Axios | HTTP Client | 1.6.0 |
| TailwindCSS | Styling | 3.3.0 |
| Node.js | Runtime | 16+ |

## 📦 Project Structure

```
logistics-frontend/
├── src/
│   ├── components/        # UI components
│   ├── pages/            # Page components
│   ├── services/         # API calls
│   ├── context/          # Auth state
│   ├── utils/            # Helper functions
│   ├── App.jsx           # Main app
│   └── index.css         # Styles
├── public/               # Static files
├── .env.local            # Configuration
├── vite.config.js        # Build config
└── tailwind.config.js    # CSS config
```

## 🎯 Features Checklist

### Authentication ✅
- [x] Login page with email/password
- [x] JWT token management
- [x] Protected routes
- [x] Auto-logout on expiration
- [x] Token persists on page reload

### Pages ✅
- [x] Dashboard with welcome screen
- [x] Products management
- [x] Orders management
- [x] Warehouses management
- [x] Inventory management
- [x] Shipments management

### Admin Features ✅
- [x] Create new items
- [x] Edit existing items
- [x] Delete items
- [x] Admin-only buttons
- [x] Confirmation dialogs

### UI/UX ✅
- [x] Responsive navigation
- [x] Mobile hamburger menu
- [x] Loading spinners
- [x] Error messages
- [x] Success notifications
- [x] Status badges
- [x] Data tables
- [x] Form modals

### API Integration ✅
- [x] Automatic JWT injection
- [x] Error handling
- [x] Multiple response formats
- [x] CORS support
- [x] API interceptors

## 🔌 Backend Requirements

Your backend should have:

1. **Running on**: `http://localhost:5103`
2. **CORS enabled** for `http://localhost:5173`
3. **Login endpoint**: `POST /api/auth/login`
4. **API endpoints** for products, orders, warehouses, inventory, shipments
5. **JWT token** returned from login

## 🚨 Common Issues & Solutions

### "Cannot connect to backend"
- Verify backend is running: `dotnet run`
- Check port is 5103
- Verify `.env.local` has correct URL

### "Login fails"
- Check credentials are correct
- Backend might not have CORS enabled
- Check browser console for errors

### "CORS error"
- Add CORS to your backend `Program.cs`
- Allow origin: `http://localhost:5173`

### "Port 5173 already in use"
- Stop other processes or use: `npm run dev -- --port 5174`

**More troubleshooting?** → See INSTALLATION_GUIDE.md

## 💡 Development Tips

### Add a New Page
1. Create `src/pages/YourPage.jsx`
2. Add API service in `src/services/apiService.js`
3. Add route in `src/App.jsx`
4. Add navigation link in `src/components/Navbar.jsx`

### Modify Styling
Edit `tailwind.config.js` for theme or `src/index.css` for globals

### Check API Calls
Open browser DevTools → Network tab → see all requests

### Debug State
Use `useAuth()` hook to access current user and token

## 🚀 Production Deployment

### Build
```bash
npm run build
```

### Output
Creates optimized `dist/` folder (~300KB)

### Deploy
Upload `dist/` to your hosting:
- Netlify
- Vercel
- AWS S3
- GitHub Pages
- Heroku
- Any web server

## 📝 File Naming Convention

- **Components**: `PascalCase.jsx` (e.g., `ProductsPage.jsx`)
- **Functions**: `camelCase.js` (e.g., `apiService.js`)
- **Styles**: `tailwind classes` in components
- **CSS**: `kebab-case.css` (e.g., `index.css`)

## 🔐 Security Notes

- JWT tokens stored in localStorage
- Tokens sent in Authorization headers
- Auto-logout on 401 response
- HTTPS recommended for production
- Validate tokens on backend
- Set secure CORS policy

## 📞 Getting Help

1. **Check the docs** - Start with README.md
2. **Review examples** - Check existing page components
3. **Read source code** - Well-commented code included
4. **Browser DevTools** - Network tab shows all API calls
5. **Backend logs** - Check backend console for errors

## 🎓 Learning Resources

- [React Documentation](https://react.dev)
- [React Router Guide](https://reactrouter.com/docs)
- [Axios Documentation](https://axios-http.com)
- [TailwindCSS Guide](https://tailwindcss.com/docs)
- [Vite Documentation](https://vitejs.dev/guide)

## 📋 Verification Checklist

Before you start, make sure:

- [ ] Node.js is installed (check: `node --version`)
- [ ] Backend is running (`dotnet run`)
- [ ] You're in the `logistics-frontend` folder
- [ ] `.env.local` exists with API URL
- [ ] Backend CORS is configured
- [ ] You have backend credentials

## 🎉 You're Ready!

Everything is set up and ready to go. Just:

1. `npm install`
2. `npm run dev`
3. Open http://localhost:5173
4. Start building!

## 📄 Next Steps

1. Read **QUICK_START.md** for a feature overview
2. Follow **INSTALLATION_GUIDE.md** for detailed setup
3. Check **README.md** for API documentation
4. Explore **File_STRUCTURE.md** for code organization

---

**Questions?** Check the documentation files or review the well-commented source code.

**Happy coding!** 🚀✨

---

*Last Updated: February 2026*  
*Version: 1.0.0*  
*Status: Production Ready ✅*
