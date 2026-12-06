using Moq;
using StudentTeacher.Api.DTOs;
using StudentTeacher.Api.Exceptions;
using StudentTeacher.Api.Models;
using StudentTeacher.Api.Repositories;
using StudentTeacher.Api.Services;
using Xunit;

namespace StudentTeacher.Tests;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<ITokenService> _tokens = new();

    private AuthService Sut()
    {
        _tokens.Setup(t => t.Create(It.IsAny<User>())).Returns("jwt-token");
        return new AuthService(_users.Object, _tokens.Object);
    }

    private static RegisterRequest Reg(string role = "Teacher", string email = "Teacher@Example.com", string pwd = "Secret@123") =>
        new("Tina Teacher", new DateOnly(1985, 2, 2), "Teacher", email, pwd, role);

    [Fact]
    public async Task Register_Valid_StoresHashedPasswordAndReturnsToken()
    {
        User? saved = null;
        _users.Setup(u => u.EmailExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _users.Setup(u => u.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
              .Callback<User, CancellationToken>((u, _) => saved = u).Returns(Task.CompletedTask);

        var result = await Sut().RegisterAsync(Reg());

        Assert.Equal("jwt-token", result.Token);
        Assert.Equal("Teacher", result.Role);
        Assert.Equal("teacher@example.com", saved!.Email);
        Assert.NotEqual("Secret@123", saved.PasswordHash);                       // never plain text
        Assert.True(BCrypt.Net.BCrypt.Verify("Secret@123", saved.PasswordHash)); // but verifiable
    }

    [Fact]
    public async Task Register_InvalidRole_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Sut().RegisterAsync(Reg(role: "Admin")));
    }

    [Fact]
    public async Task Register_ShortPassword_Throws()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => Sut().RegisterAsync(Reg(pwd: "short")));
    }

    [Fact]
    public async Task Register_DuplicateEmail_ThrowsDuplicateEmailException()
    {
        _users.Setup(u => u.EmailExistsAsync("teacher@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateEmailException>(() => Sut().RegisterAsync(Reg()));
    }

    [Fact]
    public async Task Login_CorrectPassword_ReturnsToken()
    {
        var user = new User { Id = 1, Name = "T", Email = "t@x.com", Role = "Teacher", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Secret@123") };
        _users.Setup(u => u.GetByEmailAsync("t@x.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var result = await Sut().LoginAsync(new LoginRequest("T@X.com", "Secret@123"));

        Assert.NotNull(result);
        Assert.Equal("jwt-token", result!.Token);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        var user = new User { Id = 1, Name = "T", Email = "t@x.com", Role = "Teacher", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Secret@123") };
        _users.Setup(u => u.GetByEmailAsync("t@x.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);

        Assert.Null(await Sut().LoginAsync(new LoginRequest("t@x.com", "wrong-password")));
    }

    [Fact]
    public async Task Login_UnknownUser_ReturnsNull()
    {
        _users.Setup(u => u.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        Assert.Null(await Sut().LoginAsync(new LoginRequest("nobody@x.com", "whatever123")));
    }
}
