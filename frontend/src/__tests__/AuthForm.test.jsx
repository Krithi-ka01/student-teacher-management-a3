import React from 'react';
import { render, screen, fireEvent } from '@testing-library/react';
import AuthForm from '../components/AuthForm';

describe('AuthForm', () => {
  test('renders login by default with a register tab', () => {
    render(<AuthForm onLogin={() => {}} onRegister={() => {}} error="" />);
    expect(screen.getByTestId('login-title')).toHaveTextContent('Welcome back');
    expect(screen.getByTestId('register-tab')).toBeInTheDocument();
  });

  test('submitting login calls onLogin with email and password', () => {
    const onLogin = jest.fn();
    render(<AuthForm onLogin={onLogin} onRegister={() => {}} error="" />);
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 't@x.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'Secret@123' } });
    fireEvent.click(screen.getByTestId('login-submit'));
    expect(onLogin).toHaveBeenCalledWith('t@x.com', 'Secret@123');
  });

  test('register mode shows Name, DOB, Designation, Role and submits all fields', () => {
    const onRegister = jest.fn();
    render(<AuthForm onLogin={() => {}} onRegister={onRegister} error="" />);
    fireEvent.click(screen.getByTestId('register-tab'));
    fireEvent.change(screen.getByLabelText('Full name'), { target: { value: 'Tina' } });
    fireEvent.change(screen.getByLabelText('Date of birth'), { target: { value: '1985-02-02' } });
    fireEvent.change(screen.getByLabelText('Designation'), { target: { value: 'Teacher' } });
    fireEvent.change(screen.getByLabelText('Role'), { target: { value: 'Teacher' } });
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 't@x.com' } });
    fireEvent.change(screen.getByLabelText('Password'), { target: { value: 'Secret@123' } });
    fireEvent.click(screen.getByTestId('login-submit'));
    expect(onRegister).toHaveBeenCalledWith({
      name: 'Tina', dateOfBirth: '1985-02-02', designation: 'Teacher', email: 't@x.com', password: 'Secret@123', role: 'Teacher'
    });
  });

  test('displays the error passed from the parent', () => {
    render(<AuthForm onLogin={() => {}} onRegister={() => {}} error="Invalid email or password." />);
    expect(screen.getByRole('alert')).toHaveTextContent('Invalid email or password.');
  });
});
