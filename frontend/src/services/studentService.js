import api from './api';

export async function getStudents() {
  const { data } = await api.get('/students');
  return data;
}

export async function createStudent(student) {
  const { data } = await api.post('/students', student);
  return data;
}

export async function updateStudent(id, student) {
  await api.put(`/students/${id}`, student);
}

export async function deleteStudent(id) {
  await api.delete(`/students/${id}`);
}
