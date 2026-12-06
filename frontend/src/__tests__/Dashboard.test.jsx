import React from 'react';
import { render, screen, fireEvent, waitFor } from '@testing-library/react';
import Dashboard from '../components/Dashboard';
import * as students from '../services/studentService';

jest.mock('../services/studentService');

const list = [{ id: 1, name: 'Asha', dateOfBirth: '2005-03-14', designation: 'Student', email: 'asha@x.com' }];
const teacher = { name: 'Tina', role: 'Teacher' };
const student = { name: 'Sam', role: 'Student' };

describe('Dashboard component (service mocked)', () => {
  beforeEach(() => jest.resetAllMocks());

  test('successful API response renders the student rows and total', async () => {
    students.getStudents.mockResolvedValue(list);
    render(<Dashboard user={teacher} />);
    expect(await screen.findByText('Asha')).toBeInTheDocument();
    expect(screen.getByTestId('total')).toHaveTextContent('1');
  });

  test('failed API response shows the server error message', async () => {
    students.getStudents.mockRejectedValue({ response: { data: { message: 'Server exploded.' } } });
    render(<Dashboard user={teacher} />);
    expect(await screen.findByRole('alert')).toHaveTextContent('Server exploded.');
  });

  test('failed API response falls back to a default message', async () => {
    students.getStudents.mockRejectedValue(new Error('network'));
    render(<Dashboard user={student} />);
    expect(await screen.findByRole('alert')).toHaveTextContent('Could not load students.');
  });

  test('Teacher sees the Add student button', async () => {
    students.getStudents.mockResolvedValue(list);
    render(<Dashboard user={teacher} />);
    await screen.findByText('Asha');
    expect(screen.getByTestId('add-student')).toBeInTheDocument();
    expect(screen.getAllByTestId('edit-student')).toHaveLength(1);
  });

  test('Student does NOT see Add / Edit / Delete controls', async () => {
    students.getStudents.mockResolvedValue(list);
    render(<Dashboard user={student} />);
    await screen.findByText('Asha');
    expect(screen.queryByTestId('add-student')).not.toBeInTheDocument();
    expect(screen.queryByTestId('edit-student')).not.toBeInTheDocument();
    expect(screen.queryByTestId('delete-student')).not.toBeInTheDocument();
    expect(screen.getByTestId('readonly-notice')).toBeInTheDocument();
  });

  test('Teacher can create a student through the form', async () => {
    students.getStudents.mockResolvedValue([]);
    students.createStudent.mockResolvedValue({ id: 2 });
    render(<Dashboard user={teacher} />);
    fireEvent.click(await screen.findByTestId('add-student'));
    fireEvent.change(screen.getByLabelText('Name'), { target: { value: 'New Kid' } });
    fireEvent.change(screen.getByLabelText('Date of birth'), { target: { value: '2006-01-01' } });
    fireEvent.change(screen.getByLabelText('Email'), { target: { value: 'kid@x.com' } });
    fireEvent.click(screen.getByTestId('save-student'));
    await waitFor(() => expect(students.createStudent).toHaveBeenCalledWith({
      name: 'New Kid', dateOfBirth: '2006-01-01', designation: 'Student', email: 'kid@x.com'
    }));
  });

  test('Teacher can delete a student after confirming', async () => {
    students.getStudents.mockResolvedValue(list);
    students.deleteStudent.mockResolvedValue();
    jest.spyOn(window, 'confirm').mockReturnValue(true);
    render(<Dashboard user={teacher} />);
    fireEvent.click(await screen.findByTestId('delete-student'));
    await waitFor(() => expect(students.deleteStudent).toHaveBeenCalledWith(1));
  });

  test('delete failure (403) shows an error message', async () => {
    students.getStudents.mockResolvedValue(list);
    students.deleteStudent.mockRejectedValue({ response: { status: 403 } });
    jest.spyOn(window, 'confirm').mockReturnValue(true);
    render(<Dashboard user={teacher} />);
    fireEvent.click(await screen.findByTestId('delete-student'));
    expect(await screen.findByRole('alert')).toHaveTextContent('Delete failed.');
  });

  test('search filters the directory', async () => {
    students.getStudents.mockResolvedValue([...list, { id: 2, name: 'Zed', dateOfBirth: '2005-01-01', designation: 'Student', email: 'z@x.com' }]);
    render(<Dashboard user={student} />);
    await screen.findByText('Asha');
    fireEvent.change(screen.getByLabelText('Search students'), { target: { value: 'zed' } });
    expect(screen.queryByText('Asha')).not.toBeInTheDocument();
    expect(screen.getByText('Zed')).toBeInTheDocument();
  });
});
