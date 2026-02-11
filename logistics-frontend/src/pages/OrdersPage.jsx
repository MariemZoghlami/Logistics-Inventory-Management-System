import React, { useState, useEffect } from 'react';
import { Navbar } from '../components/Navbar';
import { LoadingSpinner } from '../components/Loading';
import { useNotification, Notification } from '../components/Notification';
import { useAuth } from '../context/AuthContext';
import { orderService } from '../services/apiService';
import { getErrorMessage } from '../utils/notifications';

export function OrdersPage() {
  const { user } = useAuth();
  const { notifications, addNotification, removeNotification } = useNotification();
  const [orders, setOrders] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [editingId, setEditingId] = useState(null);
  const [formData, setFormData] = useState({
    orderNumber: '',
    customerId: '',
    orderDate: new Date().toISOString().split('T')[0],
    totalAmount: '',
    status: 'Pending',
  });

  useEffect(() => {
    fetchOrders();
  }, []);

  const fetchOrders = async () => {
    try {
      setLoading(true);
      const data = await orderService.getAll();
      setOrders(Array.isArray(data) ? data : data.data || []);
    } catch (error) {
      const errorMsg = getErrorMessage(error);
      addNotification(errorMsg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleAddClick = () => {
    setEditingId(null);
    setFormData({ orderNumber: '', customerId: '', orderDate: new Date().toISOString().split('T')[0], totalAmount: '', status: 'Pending' });
    setShowForm(true);
  };

  const handleEditClick = (order) => {
    setEditingId(order.id);
    setFormData({
      orderNumber: order.orderNumber,
      customerId: order.customerId,
      orderDate: order.orderDate?.split('T')[0] || '',
      totalAmount: order.totalAmount,
      status: order.status,
    });
    setShowForm(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editingId) {
        await orderService.update(editingId, formData);
        addNotification('Order updated successfully', 'success');
      } else {
        await orderService.create(formData);
        addNotification('Order created successfully', 'success');
      }
      setShowForm(false);
      fetchOrders();
    } catch (error) {
      const errorMsg = getErrorMessage(error);
      addNotification(errorMsg, 'error');
    }
  };

  const handleDelete = async (id) => {
    if (window.confirm('Are you sure you want to delete this order?')) {
      try {
        await orderService.delete(id);
        addNotification('Order deleted successfully', 'success');
        fetchOrders();
      } catch (error) {
        const errorMsg = getErrorMessage(error);
        addNotification(errorMsg, 'error');
      }
    }
  };

  const isAdmin = user?.role === 'Admin';

  return (
    <div className="min-h-screen bg-gray-50">
      <Navbar />

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="flex justify-between items-center mb-8">
          <h1 className="text-3xl font-bold text-gray-800">Orders</h1>
          {isAdmin && (
            <button
              onClick={handleAddClick}
              className="bg-primary-600 hover:bg-primary-700 text-white px-6 py-2 rounded-lg transition"
            >
              Add Order
            </button>
          )}
        </div>

        {notifications.map((notif) => (
          <div key={notif.id} className="mb-4">
            <Notification
              message={notif.message}
              type={notif.type}
              onClose={() => removeNotification(notif.id)}
            />
          </div>
        ))}

        {showForm && (
          <OrderForm
            data={formData}
            onChange={setFormData}
            onSubmit={handleSubmit}
            onCancel={() => setShowForm(false)}
            isEditing={!!editingId}
          />
        )}

        {loading ? (
          <LoadingSpinner />
        ) : orders.length === 0 ? (
          <div className="text-center py-12">
            <p className="text-gray-500 text-lg">No orders found</p>
          </div>
        ) : (
          <div className="overflow-x-auto bg-white rounded-lg shadow">
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-100">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">ID</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Order #</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Customer ID</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Date</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Total</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Status</th>
                  {isAdmin && <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Actions</th>}
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-200">
                {orders.map((order) => (
                  <tr key={order.id} className="hover:bg-gray-50">
                    <td className="px-6 py-4 text-sm text-gray-900">{order.id}</td>
                    <td className="px-6 py-4 text-sm text-gray-900 font-medium">{order.orderNumber}</td>
                    <td className="px-6 py-4 text-sm text-gray-600">{order.customerId}</td>
                    <td className="px-6 py-4 text-sm text-gray-600">{new Date(order.orderDate).toLocaleDateString()}</td>
                    <td className="px-6 py-4 text-sm text-gray-900 font-semibold">${parseFloat(order.totalAmount).toFixed(2)}</td>
                    <td className="px-6 py-4 text-sm">
                      <StatusBadge status={order.status} />
                    </td>
                    {isAdmin && (
                      <td className="px-6 py-4 text-sm space-x-2">
                        <button
                          onClick={() => handleEditClick(order)}
                          className="bg-blue-500 hover:bg-blue-600 text-white px-3 py-1 rounded"
                        >
                          Edit
                        </button>
                        <button
                          onClick={() => handleDelete(order.id)}
                          className="bg-red-500 hover:bg-red-600 text-white px-3 py-1 rounded"
                        >
                          Delete
                        </button>
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}

function StatusBadge({ status }) {
  const colors = {
    'Pending': 'bg-yellow-100 text-yellow-800',
    'Shipped': 'bg-blue-100 text-blue-800',
    'Delivered': 'bg-green-100 text-green-800',
    'Cancelled': 'bg-red-100 text-red-800',
  };
  return <span className={`px-3 py-1 rounded-full text-xs font-semibold ${colors[status] || 'bg-gray-100 text-gray-800'}`}>{status}</span>;
}

function OrderForm({ data, onChange, onSubmit, onCancel, isEditing }) {
  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 mb-8">
      <div className="bg-white rounded-lg p-8 max-w-md w-full">
        <h2 className="text-2xl font-bold mb-6">{isEditing ? 'Edit Order' : 'Add New Order'}</h2>
        <form onSubmit={onSubmit} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Order Number</label>
            <input
              type="text"
              value={data.orderNumber}
              onChange={(e) => onChange({ ...data, orderNumber: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Customer ID</label>
            <input
              type="text"
              value={data.customerId}
              onChange={(e) => onChange({ ...data, customerId: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Order Date</label>
            <input
              type="date"
              value={data.orderDate}
              onChange={(e) => onChange({ ...data, orderDate: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Total Amount</label>
            <input
              type="number"
              step="0.01"
              value={data.totalAmount}
              onChange={(e) => onChange({ ...data, totalAmount: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Status</label>
            <select
              value={data.status}
              onChange={(e) => onChange({ ...data, status: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
            >
              <option>Pending</option>
              <option>Shipped</option>
              <option>Delivered</option>
              <option>Cancelled</option>
            </select>
          </div>
          <div className="flex space-x-4">
            <button
              type="submit"
              className="flex-1 bg-primary-600 hover:bg-primary-700 text-white py-2 rounded-lg transition"
            >
              {isEditing ? 'Update' : 'Create'}
            </button>
            <button
              type="button"
              onClick={onCancel}
              className="flex-1 bg-gray-400 hover:bg-gray-500 text-white py-2 rounded-lg transition"
            >
              Cancel
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
