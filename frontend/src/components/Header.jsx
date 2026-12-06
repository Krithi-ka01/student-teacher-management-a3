import React from 'react';

export default function Header({ user, onLogout }) {
  return (
    <header>
      <div className="brand small">C</div>
      <div><b>CampusDesk</b><small>Student & Teacher Portal</small></div>
      <div className="spacer" />
      <span className="role" data-testid="role-badge">{user.role}</span>
      <span>{user.name}</span>
      <button data-testid="logout" onClick={onLogout}>Sign out</button>
    </header>
  );
}
