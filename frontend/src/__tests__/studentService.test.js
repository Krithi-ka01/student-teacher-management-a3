import api from '../services/api';
import { getStudents, createStudent, updateStudent, deleteStudent } from '../services/studentService';

jest.mock('../services/api', () => ({
  __esModule: true,
  default: { get: jest.fn(), post: jest.fn(), put: jest.fn(), delete: jest.fn() }
}));

describe('studentService (API calls mocked with Jest)', () => {
  beforeEach(() => jest.clearAllMocks());

  test('getStudents returns data on a successful API response', async () => {
    api.get.mockResolvedValueOnce({ data: [{ id: 1, name: 'Asha' }] });
    const result = await getStudents();
    expect(api.get).toHaveBeenCalledWith('/students');
    expect(result).toEqual([{ id: 1, name: 'Asha' }]);
  });

  test('getStudents propagates the error on a failed API response', async () => {
    api.get.mockRejectedValueOnce({ response: { status: 500 } });
    await expect(getStudents()).rejects.toEqual({ response: { status: 500 } });
  });

  test('createStudent POSTs the payload and returns the created record', async () => {
    const payload = { name: 'New', email: 'n@x.com' };
    api.post.mockResolvedValueOnce({ data: { id: 5, ...payload } });
    expect(await createStudent(payload)).toEqual({ id: 5, ...payload });
    expect(api.post).toHaveBeenCalledWith('/students', payload);
  });

  test('createStudent rejects with 403 when a Student tries to write', async () => {
    api.post.mockRejectedValueOnce({ response: { status: 403 } });
    await expect(createStudent({})).rejects.toMatchObject({ response: { status: 403 } });
  });

  test('updateStudent PUTs to /students/:id', async () => {
    api.put.mockResolvedValueOnce({});
    await updateStudent(3, { name: 'X' });
    expect(api.put).toHaveBeenCalledWith('/students/3', { name: 'X' });
  });

  test('deleteStudent calls DELETE /students/:id', async () => {
    api.delete.mockResolvedValueOnce({});
    await deleteStudent(9);
    expect(api.delete).toHaveBeenCalledWith('/students/9');
  });
});
