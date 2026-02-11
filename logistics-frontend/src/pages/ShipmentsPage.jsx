import React, { useState, useEffect } from 'react';
import { Navbar } from '../components/Navbar';
import { LoadingSpinner } from '../components/Loading';
import { useNotification, Notification } from '../components/Notification';
import { useAuth } from '../context/AuthContext';
import { shipmentService } from '../services/apiService';
import { getErrorMessage } from '../utils/notifications';

export function ShipmentsPage() {
  const { user } = useAuth();
  const { notifications, addNotification, removeNotification } = useNotification();
  const [shipments, setShipments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [editingId, setEditingId] = useState(null);
  const [formData, setFormData] = useState({
    trackingNumber: '',
    orderId: '',
    origin: '',
    destination: '',
    shippedDate: new Date().toISOString().split('T')[0],
    estimatedDelivery: '',
    status: 'Pending',
  });

  useEffect(() => {
    fetchShipments();
  }, []);

  const fetchShipments = async () => {
    try {
      setLoading(true);
      const data = await shipmentService.getAll();
      setShipments(Array.isArray(data) ? data : data.data || []);
    } catch (error) {
      const errorMsg = getErrorMessage(error);
      addNotification(errorMsg, 'error');
    } finally {
      setLoading(false);
    }
  };

  const handleAddClick = () => {
    setEditingId(null);
    setFormData({ trackingNumber: '', orderId: '', origin: '', destination: '', shippedDate: new Date().toISOString().split('T')[0], estimatedDelivery: '', status: 'Pending' });
    setShowForm(true);
  };

  const handleEditClick = (shipment) => {
    setEditingId(shipment.id);
    setFormData({
      trackingNumber: shipment.trackingNumber,
      orderId: shipment.orderId,
      origin: shipment.origin,
      destination: shipment.destination,
      shippedDate: shipment.shippedDate?.split('T')[0] || '',
      estimatedDelivery: shipment.estimatedDelivery?.split('T')[0] || '',
      status: shipment.status,
    });
    setShowForm(true);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (editingId) {
        await shipmentService.update(editingId, formData);
        addNotification('Shipment updated successfully', 'success');
      } else {
        await shipmentService.create(formData);
        addNotification('Shipment created successfully', 'success');
      }
      setShowForm(false);
      fetchShipments();
    } catch (error) {
      const errorMsg = getErrorMessage(error);
      addNotification(errorMsg, 'error');
    }
  };

  const handleDelete = async (id) => {
    if (window.confirm('Are you sure you want to delete this shipment?')) {
      try {
        await shipmentService.delete(id);
        addNotification('Shipment deleted successfully', 'success');
        fetchShipments();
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
          <h1 className="text-3xl font-bold text-gray-800">Shipments</h1>
          {isAdmin && (
            <button
              onClick={handleAddClick}
              className="bg-primary-600 hover:bg-primary-700 text-white px-6 py-2 rounded-lg transition"
            >
              Add Shipment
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
          <ShipmentForm
            data={formData}
            onChange={setFormData}
            onSubmit={handleSubmit}
            onCancel={() => setShowForm(false)}
            isEditing={!!editingId}
          />
        )}

        {loading ? (
          <LoadingSpinner />
        ) : shipments.length === 0 ? (
          <div className="text-center py-12">
            <p className="text-gray-500 text-lg">No shipments found</p>
          </div>
        ) : (
          <div className="overflow-x-auto bg-white rounded-lg shadow">
            <table className="min-w-full divide-y divide-gray-200">
              <thead className="bg-gray-100">
                <tr>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">ID</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Tracking #</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Order ID</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Origin</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Destination</th>
                  <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Status</th>
                  {isAdmin && <th className="px-6 py-3 text-left text-xs font-medium text-gray-700 uppercase">Actions</th>}
                </tr>
              </thead>
              <tbody className="divide-y divide-gray-200">
                {shipments.map((shipment) => (
                  <tr key={shipment.id} className="hover:bg-gray-50">
                    <td className="px-6 py-4 text-sm text-gray-900">{shipment.id}</td>
                    <td className="px-6 py-4 text-sm text-gray-900 font-medium">{shipment.trackingNumber}</td>
                    <td className="px-6 py-4 text-sm text-gray-600">{shipment.orderId}</td>
                    <td className="px-6 py-4 text-sm text-gray-600">{shipment.origin}</td>
                    <td className="px-6 py-4 text-sm text-gray-600">{shipment.destination}</td>
                    <td className="px-6 py-4 text-sm">
                      <ShipmentStatusBadge status={shipment.status} />
                    </td>
                    {isAdmin && (
                      <td className="px-6 py-4 text-sm space-x-2">
                        <button
                          onClick={() => handleEditClick(shipment)}
                          className="bg-blue-500 hover:bg-blue-600 text-white px-3 py-1 rounded"
                        >
                          Edit
                        </button>
                        <button
                          onClick={() => handleDelete(shipment.id)}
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

function ShipmentStatusBadge({ status }) {
  const colors = {
    'Pending': 'bg-yellow-100 text-yellow-800',
    'In Transit': 'bg-blue-100 text-blue-800',
    'Delivered': 'bg-green-100 text-green-800',
    'Failed': 'bg-red-100 text-red-800',
  };
  return <span className={`px-3 py-1 rounded-full text-xs font-semibold ${colors[status] || 'bg-gray-100 text-gray-800'}`}>{status}</span>;
}

function ShipmentForm({ data, onChange, onSubmit, onCancel, isEditing }) {
  return (
    <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center p-4 mb-8 overflow-y-auto">
      <div className="bg-white rounded-lg p-8 max-w-md w-full my-8">
        <h2 className="text-2xl font-bold mb-6">{isEditing ? 'Edit Shipment' : 'Add New Shipment'}</h2>
        <form onSubmit={onSubmit} className="space-y-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Tracking Number</label>
            <input
              type="text"
              value={data.trackingNumber}
              onChange={(e) => onChange({ ...data, trackingNumber: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Order ID</label>
            <input
              type="text"
              value={data.orderId}
              onChange={(e) => onChange({ ...data, orderId: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Origin</label>
            <input
              type="text"
              value={data.origin}
              onChange={(e) => onChange({ ...data, origin: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Destination</label>
            <input
              type="text"
              value={data.destination}
              onChange={(e) => onChange({ ...data, destination: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Shipped Date</label>
            <input
              type="date"
              value={data.shippedDate}
              onChange={(e) => onChange({ ...data, shippedDate: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
              required
            />
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Estimated Delivery</label>
            <input
              type="date"
              value={data.estimatedDelivery}
              onChange={(e) => onChange({ ...data, estimatedDelivery: e.target.value })}
              className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-primary-500 outline-none"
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
              <option>In Transit</option>
              <option>Delivered</option>
              <option>Failed</option>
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
