using StudentTeacher.Api.DTOs;
using StudentTeacher.Api.Exceptions;
using StudentTeacher.Api.Models;
using StudentTeacher.Api.Repositories;

namespace StudentTeacher.Api.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
}

public class AuthService(IUserRepository users, ITokenService tokens) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Role is not ("Student" or "Teacher"))
            throw new ArgumentException("Role must be Student or Teacher.");
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Designation))
            throw new ArgumentException("Name, designation and email are required.");
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 8)
            throw new ArgumentException("Password must be at least 8 characters.");
        if (request.DateOfBirth >= DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Date of birth must be in the past.");

        var email = request.Email.Trim().ToLowerInvariant();
        if (await users.EmailExistsAsync(email, ct)) throw new DuplicateEmailException(email);

        var user = new User
        {
            Name = request.Name.Trim(),
            DateOfBirth = request.DateOfBirth,
            Designation = request.Designation.Trim(),
            Email = email,
            Role = request.Role,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };
        await users.AddAsync(user, ct);
        return new AuthResponse(tokens.Create(user), user.Name, user.Email, user.Role);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password)) return null;

        var user = await users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), ct);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash)) return null;
        return new AuthResponse(tokens.Create(user), user.Name, user.Email, user.Role);
    }
}
