using StudentTeacher.Api.DTOs;
using StudentTeacher.Api.Exceptions;
using StudentTeacher.Api.Models;
using StudentTeacher.Api.Repositories;

namespace StudentTeacher.Api.Services;

public interface IStudentService
{
    Task<IReadOnlyList<StudentResponse>> GetAllAsync(CancellationToken ct = default);
    Task<StudentResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<StudentResponse> CreateAsync(StudentRequest request, int? teacherId, CancellationToken ct = default);
    Task<bool> UpdateAsync(int id, StudentRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

public class StudentService(IStudentRepository repository) : IStudentService
{
    public async Task<IReadOnlyList<StudentResponse>> GetAllAsync(CancellationToken ct = default) =>
        (await repository.GetAllAsync(ct)).Select(ToResponse).ToList();

    public async Task<StudentResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) return null;
        var s = await repository.GetByIdAsync(id, ct);
        return s is null ? null : ToResponse(s);
    }

    public async Task<StudentResponse> CreateAsync(StudentRequest request, int? teacherId, CancellationToken ct = default)
    {
        Validate(request);
        var email = request.Email.Trim().ToLowerInvariant();
        if (await repository.EmailExistsAsync(email, null, ct)) throw new DuplicateEmailException(email);

        var student = new Student
        {
            Name = request.Name.Trim(),
            DateOfBirth = request.DateOfBirth,
            Designation = request.Designation.Trim(),
            Email = email,
            CreatedByTeacherId = teacherId,
            CreatedAt = DateTime.UtcNow
        };
        await repository.AddAsync(student, ct);
        return ToResponse(student);
    }

    public async Task<bool> UpdateAsync(int id, StudentRequest request, CancellationToken ct = default)
    {
        Validate(request);
        if (id <= 0) return false;
        var student = await repository.GetByIdAsync(id, ct);
        if (student is null) return false;

        var email = request.Email.Trim().ToLowerInvariant();
        if (await repository.EmailExistsAsync(email, id, ct)) throw new DuplicateEmailException(email);

        student.Name = request.Name.Trim();
        student.DateOfBirth = request.DateOfBirth;
        student.Designation = request.Designation.Trim();
        student.Email = email;
        await repository.UpdateAsync(student, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) return false;
        var student = await repository.GetByIdAsync(id, ct);
        if (student is null) return false;
        await repository.DeleteAsync(student, ct);
        return true;
    }

    private static void Validate(StudentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.Name)) throw new ArgumentException("Name is required.");
        if (string.IsNullOrWhiteSpace(request.Email)) throw new ArgumentException("Email is required.");
        if (string.IsNullOrWhiteSpace(request.Designation)) throw new ArgumentException("Designation is required.");
        if (request.DateOfBirth >= DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Date of birth must be in the past.");
    }

    private static StudentResponse ToResponse(Student s) => new(s.Id, s.Name, s.DateOfBirth, s.Designation, s.Email);
}
