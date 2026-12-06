import React, { useState } from 'react';

const emptyForm = { name: '', dateOfBirth: '', designation: '', email: '', password: '', role: 'Student' };

export default function AuthForm({ onLogin, onRegister, error }) {
  const [mode, setMode] = useState('login');
  const [form, setForm] = useState(emptyForm);

  const change = (e) => setForm({ ...form, [e.target.name]: e.target.value });
  const switchMode = (m) => { setMode(m); setForm(emptyForm); };

  const submit = (e) => {
    e.preventDefault();
    if (mode === 'login') onLogin(form.email, form.password);
    else onRegister({ name: form.name, dateOfBirth: form.dateOfBirth, designation: form.designation, email: form.email, password: form.password, role: form.role });
  };

  return (
    <main className="auth">
      <section className="panel">
        <div className="brand">C</div>
        <p className="eyebrow">CAMPUSDESK</p>
        <h1 data-testid="login-title">{mode === 'login' ? 'Welcome back' : 'Create your account'}</h1>
        <p className="muted">Student & Teacher Portal</p>

        <div className="tabs">
          <button type="button" data-testid="login-tab" onClick={() => switchMode('login')}>Sign in</button>
          <button type="button" data-testid="register-tab" onClick={() => switchMode('register')}>Create account</button>
        </div>

        <form onSubmit={submit}>
          {mode === 'register' && (
            <>
              <label htmlFor="name">Full name
                <input id="name" name="name" required value={form.name} onChange={change} />
              </label>
              <label htmlFor="dob">Date of birth
                <input id="dob" type="date" name="dateOfBirth" required value={form.dateOfBirth} onChange={change} />
              </label>
              <label htmlFor="designation">Designation
                <input id="designation" name="designation" required value={form.designation} onChange={change} />
              </label>
              <label htmlFor="role">Role
                <select id="role" name="role" value={form.role} onChange={change}>
                  <option value="Student">Student</option>
                  <option value="Teacher">Teacher</option>
                </select>
              </label>
            </>
          )}
          <label htmlFor="email">Email
            <input id="email" name="email" type="email" required value={form.email} onChange={change} />
          </label>
          <label htmlFor="password">Password
            <input id="password" name="password" type="password" minLength="8" required value={form.password} onChange={change} />
          </label>
          <button className="primary" data-testid="login-submit">{mode === 'login' ? 'Sign in' : 'Create account'}</button>
        </form>

        {error && <p className="error" role="alert">{error}</p>}
      </section>
    </main>
  );
}
