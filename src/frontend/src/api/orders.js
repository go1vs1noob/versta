import { api } from './client';

export const createOrder = (payload) => api.post('/api/orders', payload).then((r) => r.data);
export const getOrders = (params) => api.get('/api/orders', { params }).then((r) => r.data);
export const getOrderByNumber = (number) => api.get(`/api/orders/${number}`).then((r) => r.data);
