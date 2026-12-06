import api from '../services/api';
import { login, register, logout, getStoredUser, errorMessage } from '../services/authService';

jest.mock('../services/api', () => ({
  __esModule: true,
  default: { get: jest.fn(), post: jest.fn() }
}));

describe('authService', () => {
  beforeEach(() => { sessionStorage.clear(); jest.clearAllMocks(); });

  test('login success stores the JWT and user in sessionStorage', async () => {
    const data = { token: 'jwt123', name: 'Tina', email: 't@x.com', role: 'Teacher' };
    api.post.mockResolvedValueOnce({ data });
    const user = await login('t@x.com', 'Secret@123');
    expect(api.post).toHaveBeenCalledWith('/auth/login', { email: 't@x.com', password: 'Secret@123' });
    expect(user.role).toBe('Teacher');
    expect(sessionStorage.getItem('token')).toBe('jwt123');
    expect(getStoredUser().name).toBe('Tina');
  });

  test('login failure does not store anything and rejects', async () => {
    api.post.mockRejectedValueOnce({ response: { status: 401, data: { message: 'Invalid email or password.' } } });
    await expect(login('a@x.com', 'wrongpass1')).rejects.toBeDefined();
    expect(sessionStorage.getItem('token')).toBeNull();
  });

  test('register posts the account details and stores the session', async () => {
    api.post.mockResolvedValueOnce({ data: { token: 'abc', name: 'S', email: 's@x.com', role: 'Student' } });
    await register({ name: 'S', role: 'Student' });
    expect(api.post).toHaveBeenCalledWith('/auth/register', { name: 'S', role: 'Student' });
    expect(sessionStorage.getItem('token')).toBe('abc');
  });

  test('logout clears the session', () => {
    sessionStorage.setItem('token', 'x');
    sessionStorage.setItem('user', '{}');
    logout();
    expect(getStoredUser()).toBeNull();
  });

  test('getStoredUser clears a corrupted session', () => {
    sessionStorage.setItem('token', 'x');
    sessionStorage.setItem('user', '{not-json');
    expect(getStoredUser()).toBeNull();
    expect(sessionStorage.getItem('token')).toBeNull();
  });

  test('errorMessage prefers server message, then validation errors, then fallback', () => {
    expect(errorMessage({ response: { data: { message: 'Boom' } } }, 'fb')).toBe('Boom');
    expect(errorMessage({ response: { data: { errors: { Email: ['Bad email.'], Password: ['Too short.'] } } } }, 'fb')).toBe('Bad email. Too short.');
    expect(errorMessage(new Error('network'), 'fallback')).toBe('fallback');
  });
});
