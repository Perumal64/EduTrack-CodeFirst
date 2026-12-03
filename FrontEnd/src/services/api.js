import axios from 'axios';
export const SESSION_KEY = 'edutrack-codefirst-session';
export function readSession() {
  try { return JSON.parse(sessionStorage.getItem(SESSION_KEY) || 'null'); }
  catch { return null; }
}
const api = axios.create({ baseURL: '/api', timeout: 15000 });
api.interceptors.request.use(config => {
  const token = readSession()?.token;
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});
api.interceptors.response.use(response => response, error => {
  if (error.response?.status === 401 && !/\/Auth\/(login|register)$/i.test(error.config?.url || '')) {
    sessionStorage.removeItem(SESSION_KEY);
    window.dispatchEvent(new Event('edutrack:expired'));
  }
  return Promise.reject(error);
});
export function errorMessage(error) {
  const data = error?.response?.data;
  if (data?.errors) return Object.values(data.errors).flat().join(' ');
  return data?.message || (error?.response?.status === 403 ? 'You do not have permission for this action.' : error?.response?.status === 401 ? 'Invalid email or password, or session expired.' : error?.response?.status === 404 ? 'The record was not found.' : 'Request failed. Check the API is running and try again.');
}
export default api;
