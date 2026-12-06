import React, { useState } from 'react';
import AuthForm from './components/AuthForm';
import Header from './components/Header';
import Dashboard from './components/Dashboard';
import * as auth from './services/authService';

export default function App() {
  const [user, setUser] = useState(() => auth.getStoredUser());
  const [error, setError] = useState('');

  const handle = (fn, fallback) => async (...args) => {
    setError('');
    try {
      setUser(await fn(...args));
    } catch (e) {
      setError(auth.errorMessage(e, fallback));
    }
  };

  const logout = () => { auth.logout(); setUser(null); setError(''); };

  if (!user) {
    return <AuthForm onLogin={handle(auth.login, 'Authentication failed.')} onRegister={handle(auth.register, 'Registration failed.')} error={error} />;
  }
  return (
    <>
      <Header user={user} onLogout={logout} />
      <Dashboard user={user} />
    </>
  );
}
