using Microsoft.EntityFrameworkCore;
using StudentTeacher.Api.Data;
using StudentTeacher.Api.Models;

namespace StudentTeacher.Api.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync(CancellationToken ct = default);
    Task<Student?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken ct = default);
    Task AddAsync(Student student, CancellationToken ct = default);
    Task UpdateAsync(Student student, CancellationToken ct = default);
    Task DeleteAsync(Student student, CancellationToken ct = default);
}

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
}

public sealed class EfStudentRepository(StudentTeacherA3Context db) : IStudentRepository
{
    public Task<List<Student>> GetAllAsync(CancellationToken ct = default) =>
        db.Students.AsNoTracking().OrderBy(s => s.Id).ToListAsync(ct);

    public Task<Student?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Students.SingleOrDefaultAsync(s => s.Id == id, ct);

    public Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken ct = default) =>
        db.Students.AnyAsync(s => s.Email == email && (excludeId == null || s.Id != excludeId), ct);

    public async Task AddAsync(Student student, CancellationToken ct = default)
    {
        db.Students.Add(student);
        await db.SaveChangesAsync(ct);
    }

    public Task UpdateAsync(Student student, CancellationToken ct = default) => db.SaveChangesAsync(ct);

    public async Task DeleteAsync(Student student, CancellationToken ct = default)
    {
        db.Students.Remove(student);
        await db.SaveChangesAsync(ct);
    }
}

public sealed class EfUserRepository(StudentTeacherA3Context db) : IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        db.Users.SingleOrDefaultAsync(u => u.Email == email, ct);

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) =>
        db.Users.AnyAsync(u => u.Email == email, ct);

    public async Task AddAsync(User user, CancellationToken ct = default)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
    }
}
