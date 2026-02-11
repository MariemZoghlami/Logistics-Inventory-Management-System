import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

export function Navbar() {
  const navigate = useNavigate();
  const { user, logout } = useAuth();
  const [menuOpen, setMenuOpen] = React.useState(false);

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  return (
    <nav className="bg-gradient-to-r from-primary-600 to-primary-700 text-white shadow-lg">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between items-center h-16">
          
          <div className="flex items-center">
            <h1 className="text-2xl font-bold">Logistics Hub</h1>
          </div>

          {/* Desktop Menu */}
          <div className="hidden md:flex items-center space-x-1">
            <NavItem to="/dashboard">Dashboard</NavItem>
            <NavItem to="/products">Products</NavItem>
            <NavItem to="/orders">Orders</NavItem>
            <NavItem to="/warehouses">Warehouses</NavItem>
            <NavItem to="/inventory">Inventory</NavItem>
            <NavItem to="/shipments">Shipments</NavItem>
          </div>

          {/* User Info */}
          <div className="flex items-center space-x-4">
            <div className="text-sm">
              <div className="font-semibold">{user?.email}</div>
              <div className="text-primary-100">{user?.role}</div>
            </div>
            <button
              onClick={handleLogout}
              className="bg-red-600 hover:bg-red-700 px-4 py-2 rounded-lg transition"
            >
              Logout
            </button>
          </div>

          {/* Mobile Toggle */}
          <button
            className="md:hidden"
            onClick={() => setMenuOpen(!menuOpen)}
          >
            <svg className="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M4 6h16M4 12h16M4 18h16" />
            </svg>
          </button>
        </div>

        {/* Mobile Menu */}
        {menuOpen && (
          <div className="md:hidden pb-4 space-y-2">
            <MobileNavItem to="/dashboard" onClick={() => setMenuOpen(false)}>Dashboard</MobileNavItem>
            <MobileNavItem to="/products" onClick={() => setMenuOpen(false)}>Products</MobileNavItem>
            <MobileNavItem to="/orders" onClick={() => setMenuOpen(false)}>Orders</MobileNavItem>
            <MobileNavItem to="/warehouses" onClick={() => setMenuOpen(false)}>Warehouses</MobileNavItem>
            <MobileNavItem to="/inventory" onClick={() => setMenuOpen(false)}>Inventory</MobileNavItem>
            <MobileNavItem to="/shipments" onClick={() => setMenuOpen(false)}>Shipments</MobileNavItem>
          </div>
        )}
      </div>
    </nav>
  );
}

function NavItem({ to, children }) {
  return (
    <Link
      to={to}
      className="px-4 py-2 rounded-lg hover:bg-primary-600 transition"
    >
      {children}
    </Link>
  );
}

function MobileNavItem({ to, children, onClick }) {
  return (
    <Link
      to={to}
      onClick={onClick}
      className="block w-full text-left px-4 py-2 rounded-lg hover:bg-primary-600 transition"
    >
      {children}
    </Link>
  );
}
