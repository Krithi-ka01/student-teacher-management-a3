import api from './api';

export async function login(email, password) {
  const { data } = await api.post('/auth/login', { email, password });
  saveSession(data);
  return data;
}

export async function register(payload) {
  const { data } = await api.post('/auth/register', payload);
  saveSession(data);
  return data;
}

export function logout() {
  sessionStorage.removeItem('token');
  sessionStorage.removeItem('user');
}

export function getStoredUser() {
  const token = sessionStorage.getItem('token');
  const saved = sessionStorage.getItem('user');
  if (!token || !saved) return null;
  try {
    return JSON.parse(saved);
  } catch {
    logout();
    return null;
  }
}

export function errorMessage(error, fallback) {
  const data = error?.response?.data;
  if (data?.message) return data.message;
  if (data?.errors) return Object.values(data.errors).flat().join(' ');
  return fallback;
}

function saveSession(data) {
  sessionStorage.setItem('token', data.token);
  sessionStorage.setItem('user', JSON.stringify(data));
}
