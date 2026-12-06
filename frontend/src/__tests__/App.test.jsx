import React from 'react';
import { render, screen, fireEvent } from '@testing-library/react';
import App from '../App';
import api from '../services/api';

jest.mock('../services/api', () => ({
  __esModule: true,
  default: { get: jest.fn(), post: jest.fn(), put: jest.fn(), delete: jest.fn() }
}));

const signIn = (email, pwd) => {
  fireEvent.change(screen.getByLabelText('Email'), { target: { value: email } });
  fireEvent.change(screen.getByLabelText('Password'), { target: { value: pwd } });
  fireEvent.click(screen.getByTestId('login-submit'));
};

describe('App (integration of components + services, API mocked)', () => {
  beforeEach(() => { sessionStorage.clear(); jest.clearAllMocks(); });

  test('shows API login error for bad credentials', async () => {
    api.post.mockRejectedValueOnce({ response: { data: { message: 'Invalid email or password.' } } });
    render(<App />);
    signIn('wrong@x.com', 'badpassword');
    expect(await screen.findByText('Invalid email or password.')).toBeInTheDocument();
  });

  test('Teacher login shows the add-student control', async () => {
    api.post.mockResolvedValueOnce({ data: { token: 't', name: 'Tina', email: 't@x.com', role: 'Teacher' } });
    api.get.mockResolvedValue({ data: [] });
    render(<App />);
    signIn('t@x.com', 'Teacher@123');
    expect(await screen.findByTestId('add-student')).toBeInTheDocument();
    expect(screen.getByTestId('role-badge')).toHaveTextContent('Teacher');
  });

  test('Student login shows the directory but no teacher controls', async () => {
    api.post.mockResolvedValueOnce({ data: { token: 's', name: 'Sam', email: 's@x.com', role: 'Student' } });
    api.get.mockResolvedValue({ data: [] });
    render(<App />);
    signIn('s@x.com', 'Student@123');
    expect(await screen.findByTestId('directory')).toBeInTheDocument();
    expect(screen.queryByTestId('add-student')).not.toBeInTheDocument();
  });

  test('logout returns to the login page and clears the session', async () => {
    api.post.mockResolvedValueOnce({ data: { token: 's', name: 'Sam', email: 's@x.com', role: 'Student' } });
    api.get.mockResolvedValue({ data: [] });
    render(<App />);
    signIn('s@x.com', 'Student@123');
    fireEvent.click(await screen.findByTestId('logout'));
    expect(await screen.findByTestId('login-title')).toBeInTheDocument();
    expect(sessionStorage.getItem('token')).toBeNull();
  });
});
