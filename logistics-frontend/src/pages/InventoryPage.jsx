import React, { useState, useEffect } from 'react';
import { Navbar } from '../components/Navbar';
import { LoadingSpinner } from '../components/Loading';
import { useNotification, Notification } from '../components/Notification';
import { useAuth } from '../context/AuthContext';
import { inventoryService } from '../services/apiService';
import { getErrorMessage } from '../utils/notifications';

export function InventoryPage() {
  const { user } = useAuth();
  const { notifications, addNotification, removeNotification } = useNotification();
  const [inventory, setInventory] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [editingId, setEditingId] = useState(null);
  const [formData, setFormData] = useState({
    productId: '',
    warehouseId: '',
    quantity: '',
    lastUpdated: new Date().toISOString().split('T')[0],
  });

  useEffect(() => {
    fetchInventory();
  }, []);

  const fetchInventory = async () => {
    try {
      setLoading(true);
      const data = await inventoryService.getAll();
      setInventory(Array.isArray(data) ? data : data.data || []);
    } catch (error) {
      const errorMsg = getErrorMessage(error);
      addNotification(errorMsg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleAddClick = () => {
    setEditingId(null);
    setFormData({ productId: '', warehouseId: '', quantity: '', lastUpdated: new Date().toISOString().split('T')[0] });
    setShowForm(true);
  };

  const handleEditClick = (inv) => {
    setEditingId(inv.id);
    setFormData({
      productId: inv.productId,
      warehouseId: inv.warehouseId,
      quantity: inv.quantity,
      lastUpdated: inv.lastUpdated?.split('T')[0] || '',
    });
    setShowForm(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editingId) {
        await inventoryService.update(editingId, formData);
        addNotification('Inventory updated successfully', 'success');
      } else {
        await inventoryService.create(formData);
        addNotification('Inventory created successfully', 'success');
      }
      setShowForm(false);
      fetchInventory();
    } catch (error) {
      const errorMsg = getErrorMessage(error);
      addNotification(errorMsg, 'error');
    }
  };

  const handleDelete = async (id) => {
    if (window.confirm('Are you sure you want to delete this inventory entry?')) {
      try {
        await inventoryService.delete(id);
        addNotification('Inventory deleted successfully', 'success');
        fetchInventory();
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
          <h1 className="text-3xl font-bold text-gray-800">Inventory</h1>
          {isAdmin && (
            <button
              onClick={handleAddClick}
              className="bg-primary-600 hover:bg-primary-700 text-white px-6 py-2 rounded-lg transition"
            >
              Add Inventory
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
          <InventoryForm
            data={formData}
            onChange={setFormData}
            onSubmit={handleSubmit}
            onCancel={() => setShowForm(false)}
            isEditing={!!editingId}
          />
        )}

        {loading ? (
          <LoadingSpinner />
        ) : inventory.length === 0 ? (
          <div className="text-center py-12">
            <p className="text-gray-500 text-lg">No inventory records found</p>
          </div>
        ) : (
          <div className="overflow-x-auto bg-white rounded-lg shadow">
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-100">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">ID</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Product ID</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Warehouse ID</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Quantity</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Last Updated</th>
                  {isAdmin && <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Actions</th>}
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-200">
                {inventory.map((inv) => (
                  <tr key={inv.id} className="hover:bg-gray-50">
                    <td className="px-6 py-4 text-sm text-gray-900">{inv.id}</td>
                    <td className="px-6 py-4 text-sm text-gray-900 font-medium">{inv.productId}</td>
                    <td className="px-6 py-4 text-sm text-gray-600">{inv.warehouseId}</td>
                    <td className="px-6 py-4 text-sm text-gray-900 font-semibold">{inv.quantity}</td>
                    <td className="px-6 py-4 text-sm text-gray-600">{new Date(inv.lastUpdated).toLocaleDateString()}</td>
                    {isAdmin && (
                      <td className="px-6 py-4 text-sm space-x-2">
                        <button
                          onClick={() => handleEditClick(inv)}
                          className="bg-blue-500 hover:bg-blue-600 text-white px-3 py-1 rounded"
                        >
                          Edit
                        </button>
                        <button
                          onClick={() => handleDelete(inv.id)}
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

function InventoryForm({ data, onChange, onSubmit, onCancel, isEditing }) {
  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 mb-8">
      <div className="bg-white rounded-lg p-8 max-w-md w-full">
        <h2 className="text-2xl font-bold mb-6">{isEditing ? 'Edit Inventory' : 'Add New Inventory'}</h2>
        <form onSubmit={onSubmit} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Product ID</label>
            <input
              type="text"
              value={data.productId}
              onChange={(e) => onChange({ ...data, productId: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Warehouse ID</label>
            <input
              type="text"
              value={data.warehouseId}
              onChange={(e) => onChange({ ...data, warehouseId: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Quantity</label>
            <input
              type="number"
              value={data.quantity}
              onChange={(e) => onChange({ ...data, quantity: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Last Updated</label>
            <input
              type="date"
              value={data.lastUpdated}
              onChange={(e) => onChange({ ...data, lastUpdated: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
            />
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
