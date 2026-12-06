import React from 'react';

/** Role-based UI: Teacher sees Actions column with Edit/Delete; Student gets a read-only table. */
export default function StudentTable({ students, isTeacher, onEdit, onDelete }) {
  return (
    <>
      <div className="table-wrap">
        <table>
          <thead>
            <tr>
              <th>Name</th><th>Date of birth</th><th>Designation</th><th>Email</th>
              {isTeacher && <th>Actions</th>}
            </tr>
          </thead>
          <tbody>
            {students.map((s) => (
              <tr key={s.id} data-testid="student-row">
                <td>{s.name}</td>
                <td>{String(s.dateOfBirth).slice(0, 10)}</td>
                <td>{s.designation}</td>
                <td>{s.email}</td>
                {isTeacher && (
                  <td>
                    <button data-testid="edit-student" onClick={() => onEdit(s)}>Edit</button>
                    <button data-testid="delete-student" onClick={() => onDelete(s.id)}>Delete</button>
                  </td>
                )}
              </tr>
            ))}
          </tbody>
        </table>
      </div>
      {students.length === 0 && <p className="muted" data-testid="empty">No students found.</p>}
      {!isTeacher && (
        <p className="notice" data-testid="readonly-notice">
          You have read-only access. Contact a teacher to change records.
        </p>
      )}
    </>
  );
}
