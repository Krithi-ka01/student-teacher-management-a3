import React, { useCallback, useEffect, useState } from 'react';
import StudentTable from './StudentTable';
import StudentForm from './StudentForm';
import { getStudents, createStudent, updateStudent, deleteStudent } from '../services/studentService';
import { errorMessage } from '../services/authService';

const blank = { name: '', dateOfBirth: '', designation: 'Student', email: '' };

export default function Dashboard({ user }) {
  const isTeacher = user.role === 'Teacher';
  const [students, setStudents] = useState([]);
  const [error, setError] = useState('');
  const [editing, setEditing] = useState(null); // null = closed, object = form initial values
  const [search, setSearch] = useState('');

  const load = useCallback(async () => {
    try {
      setStudents(await getStudents());
      setError('');
    } catch (e) {
      setError(errorMessage(e, 'Could not load students.'));
    }
  }, []);

  useEffect(() => { load(); }, [load]);

  const save = async (form) => {
    setError('');
    const payload = { name: form.name, dateOfBirth: form.dateOfBirth, designation: form.designation, email: form.email };
    try {
      if (form.id) await updateStudent(form.id, payload);
      else await createStudent(payload);
      setEditing(null);
      await load();
    } catch (e) {
      setError(errorMessage(e, 'Unable to save student.'));
    }
  };

  const remove = async (id) => {
    if (!window.confirm('Delete this student record?')) return;
    try {
      await deleteStudent(id);
      await load();
    } catch (e) {
      setError(errorMessage(e, 'Delete failed.'));
    }
  };

  const edit = (s) => setEditing({ id: s.id, name: s.name, dateOfBirth: String(s.dateOfBirth).slice(0, 10), designation: s.designation, email: s.email });

  const visible = students.filter((s) => `${s.name} ${s.email}`.toLowerCase().includes(search.toLowerCase()));

  return (
    <main className="dashboard">
      <div className="hero">
        <div>
          <p className="eyebrow">YOUR WORKSPACE</p>
          <h1>Hello, {user.name}</h1>
          <p className="muted">Manage student information in one place.</p>
        </div>
        {isTeacher && (
          <button className="primary" data-testid="add-student" onClick={() => { setEditing(blank); setError(''); }}>
            + Add student
          </button>
        )}
      </div>

      <section className="stats">
        <article><small>TOTAL STUDENTS</small><strong data-testid="total">{students.length}</strong><small>Records in directory</small></article>
        <article><small>YOUR ROLE</small><strong>{user.role}</strong><small>Access level</small></article>
        <article><small>ACCESS STATUS</small><strong>Active</strong><small>Authenticated session</small></article>
      </section>

      {isTeacher && editing && (
        <StudentForm key={editing.id ?? 'new'} initial={editing} onSave={save} onCancel={() => setEditing(null)} />
      )}

      {error && <p className="error" role="alert">{error}</p>}

      <section className="panel" data-testid="directory">
        <div className="directory-head">
          <div><h2>Student directory</h2><p className="muted">Browse student information</p></div>
          <input aria-label="Search students" placeholder="Search students..." value={search} onChange={(e) => setSearch(e.target.value)} />
        </div>
        <StudentTable students={visible} isTeacher={isTeacher} onEdit={edit} onDelete={remove} />
      </section>
    </main>
  );
}
