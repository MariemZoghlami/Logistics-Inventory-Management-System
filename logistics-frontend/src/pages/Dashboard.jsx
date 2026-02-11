import React from 'react';
import { Navbar } from '../components/Navbar';
import { useAuth } from '../context/AuthContext';
import { useNavigate } from 'react-router-dom';

export function Dashboard() {
  const { user } = useAuth();
  const navigate = useNavigate();

  return (
    <div className="min-h-screen bg-gray-50">
      <Navbar />
      
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
        <div className="bg-white rounded-lg shadow-lg p-8 mb-8">
          <h1 className="text-4xl font-bold text-gray-800 mb-4">
            Welcome back, {user?.email}!
          </h1>
          <p className="text-lg text-gray-600 mb-2">
            Role: <span className="font-semibold text-primary-600">{user?.role}</span>
          </p>
          <p className="text-gray-600">
            Use the navigation menu above to manage your inventory, products, orders, warehouses, and shipments.
          </p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          <DashboardCard
            title="Products"
            description="Manage your product catalog"
            icon="📦"
            color="bg-blue-100"
            onClick={() => navigate('/products')}
          />
          <DashboardCard
            title="Orders"
            description="Track and manage orders"
            icon="📋"
            color="bg-green-100"
            onClick={() => navigate('/orders')}
          />
          <DashboardCard
            title="Warehouses"
            description="Manage warehouse locations"
            icon="🏭"
            color="bg-purple-100"
            onClick={() => navigate('/warehouses')}
          />
          <DashboardCard
            title="Inventory"
            description="Track inventory levels"
            icon="📊"
            color="bg-orange-100"
            onClick={() => navigate('/inventory')}
          />
          <DashboardCard
            title="Shipments"
            description="Monitor shipments and deliveries"
            icon="🚚"
            color="bg-red-100"
            onClick={() => navigate('/shipments')}
          />
          <DashboardCard
            title="System Status"
            description="Check system health"
            icon="✅"
            color="bg-yellow-100"
            onClick={() => navigate('/dashboard')}
          />
        </div>
      </div>
    </div>
  );
}

function DashboardCard({ title, description, icon, color, onClick }) {
  return (
    <div
      onClick={onClick}
      className={`${color} cursor-pointer rounded-lg p-6 shadow-md hover:shadow-lg transition transform hover:scale-105`}
    >
      <div className="text-4xl mb-4">{icon}</div>
      <h3 className="text-xl font-bold text-gray-800 mb-2">{title}</h3>
      <p className="text-gray-600">{description}</p>
    </div>
  );
}
