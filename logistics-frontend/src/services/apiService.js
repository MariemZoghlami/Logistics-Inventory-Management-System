import apiClient from './apiClient';

// Auth Services
export const authService = {
  login: async (email, password) => {
    const response = await apiClient.post('/auth/login', { email, password });
    return response.data;
  },
};

// Product Services
export const productService = {
  getAll: async () => {
    const response = await apiClient.get('/products');
    return response.data;
  },
  create: async (product) => {
    const response = await apiClient.post('/products', product);
    return response.data;
  },
  update: async (id, product) => {
    const response = await apiClient.put(`/products/${id}`, product);
    return response.data;
  },
  delete: async (id) => {
    const response = await apiClient.delete(`/products/${id}`);
    return response.data;
  },
};

// Order Services
export const orderService = {
  getAll: async () => {
    const response = await apiClient.get('/orders');
    return response.data;
  },
  create: async (order) => {
    const response = await apiClient.post('/orders', order);
    return response.data;
  },
  update: async (id, order) => {
    const response = await apiClient.put(`/orders/${id}`, order);
    return response.data;
  },
  delete: async (id) => {
    const response = await apiClient.delete(`/orders/${id}`);
    return response.data;
  },
};

// Warehouse Services
export const warehouseService = {
  getAll: async () => {
    const response = await apiClient.get('/warehouses');
    return response.data;
  },
  create: async (warehouse) => {
    const response = await apiClient.post('/warehouses', warehouse);
    return response.data;
  },
  update: async (id, warehouse) => {
    const response = await apiClient.put(`/warehouses/${id}`, warehouse);
    return response.data;
  },
  delete: async (id) => {
    const response = await apiClient.delete(`/warehouses/${id}`);
    return response.data;
  },
};

// Inventory Services
export const inventoryService = {
  getAll: async () => {
    const response = await apiClient.get('/inventories');
    return response.data;
  },
  create: async (inventory) => {
    const response = await apiClient.post('/inventories', inventory);
    return response.data;
  },
  update: async (id, inventory) => {
    const response = await apiClient.put(`/inventories/${id}`, inventory);
    return response.data;
  },
  delete: async (id) => {
    const response = await apiClient.delete(`/inventories/${id}`);
    return response.data;
  },
};

// Shipment Services
export const shipmentService = {
  getAll: async () => {
    const response = await apiClient.get('/shipments');
    return response.data;
  },
  create: async (shipment) => {
    const response = await apiClient.post('/shipments', shipment);
    return response.data;
  },
  update: async (id, shipment) => {
    const response = await apiClient.put(`/shipments/${id}`, shipment);
    return response.data;
  },
  delete: async (id) => {
    const response = await apiClient.delete(`/shipments/${id}`);
    return response.data;
  },
};
