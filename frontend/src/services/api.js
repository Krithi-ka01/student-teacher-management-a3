import axios from 'axios';

// Same-origin '/api' : Vite proxy in dev, the IIS Express site in deployment.
const api = axios.create({ baseURL: '/api' });

// JWT is sent in the Authorization header of every authenticated request.
api.interceptors.request.use((config) => {
  const token = sessionStorage.getItem('token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

// Expired / invalid token -> forget the session.
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      sessionStorage.removeItem('token');
      sessionStorage.removeItem('user');
    }
    return Promise.reject(error);
  }
);

export default api;
