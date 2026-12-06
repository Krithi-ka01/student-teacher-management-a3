import api from '../services/api';

describe('api JWT interceptor', () => {
  beforeEach(() => sessionStorage.clear());

  test('adds the Bearer token header when a token exists', async () => {
    sessionStorage.setItem('token', 'my-jwt');
    const handler = api.interceptors.request.handlers[0].fulfilled;
    const config = await handler({ headers: {} });
    expect(config.headers.Authorization).toBe('Bearer my-jwt');
  });

  test('does not add a header when there is no token', async () => {
    const handler = api.interceptors.request.handlers[0].fulfilled;
    const config = await handler({ headers: {} });
    expect(config.headers.Authorization).toBeUndefined();
  });

  test('a 401 response clears the stored session', async () => {
    sessionStorage.setItem('token', 'expired');
    sessionStorage.setItem('user', '{}');
    const rejected = api.interceptors.response.handlers[0].rejected;
    await expect(rejected({ response: { status: 401 } })).rejects.toBeDefined();
    expect(sessionStorage.getItem('token')).toBeNull();
  });
});
