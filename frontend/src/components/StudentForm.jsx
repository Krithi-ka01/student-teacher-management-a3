import React, { useState } from 'react';

export default function StudentForm({ initial, onSave, onCancel }) {
  const [form, setForm] = useState(initial);
  const change = (e) => setForm({ ...form, [e.target.name]: e.target.value });

  return (
    <section className="panel editor" data-testid="student-form">
      <h2>{initial.id ? 'Edit student' : 'Add student'}</h2>
      <form onSubmit={(e) => { e.preventDefault(); onSave(form); }}>
        <label htmlFor="s-name">Name
          <input id="s-name" name="name" required value={form.name} onChange={change} />
        </label>
        <label htmlFor="s-dob">Date of birth
          <input id="s-dob" type="date" name="dateOfBirth" required value={form.dateOfBirth} onChange={change} />
        </label>
        <label htmlFor="s-designation">Designation
          <input id="s-designation" name="designation" required value={form.designation} onChange={change} />
        </label>
        <label htmlFor="s-email">Email
          <input id="s-email" type="email" name="email" required value={form.email} onChange={change} />
        </label>
        <button className="primary" data-testid="save-student">Save</button>
        <button type="button" onClick={onCancel}>Cancel</button>
      </form>
    </section>
  );
}
