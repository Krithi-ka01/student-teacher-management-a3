import React from 'react';
import { render, screen, fireEvent } from '@testing-library/react';
import StudentTable from '../components/StudentTable';

const students = [
  { id: 1, name: 'Asha', dateOfBirth: '2005-03-14', designation: 'Student', email: 'asha@x.com' },
  { id: 2, name: 'Karthik', dateOfBirth: '2004-11-02', designation: 'Student', email: 'k@x.com' }
];

describe('StudentTable - role based UI', () => {
  test('renders one row per student', () => {
    render(<StudentTable students={students} isTeacher={false} />);
    expect(screen.getAllByTestId('student-row')).toHaveLength(2);
    expect(screen.getByText('Asha')).toBeInTheDocument();
  });

  test('Teacher sees Actions column with Edit and Delete buttons', () => {
    render(<StudentTable students={students} isTeacher onEdit={() => {}} onDelete={() => {}} />);
    expect(screen.getByText('Actions')).toBeInTheDocument();
    expect(screen.getAllByTestId('edit-student')).toHaveLength(2);
    expect(screen.getAllByTestId('delete-student')).toHaveLength(2);
    expect(screen.queryByTestId('readonly-notice')).not.toBeInTheDocument();
  });

  test('Student sees a read-only table (no Edit/Delete, notice shown)', () => {
    render(<StudentTable students={students} isTeacher={false} />);
    expect(screen.queryByText('Actions')).not.toBeInTheDocument();
    expect(screen.queryByTestId('edit-student')).not.toBeInTheDocument();
    expect(screen.queryByTestId('delete-student')).not.toBeInTheDocument();
    expect(screen.getByTestId('readonly-notice')).toBeInTheDocument();
  });

  test('Edit and Delete buttons call their handlers with the right data', () => {
    const onEdit = jest.fn(); const onDelete = jest.fn();
    render(<StudentTable students={students} isTeacher onEdit={onEdit} onDelete={onDelete} />);
    fireEvent.click(screen.getAllByTestId('edit-student')[0]);
    fireEvent.click(screen.getAllByTestId('delete-student')[1]);
    expect(onEdit).toHaveBeenCalledWith(students[0]);
    expect(onDelete).toHaveBeenCalledWith(2);
  });

  test('shows an empty message when there are no students', () => {
    render(<StudentTable students={[]} isTeacher={false} />);
    expect(screen.getByTestId('empty')).toBeInTheDocument();
  });
});
