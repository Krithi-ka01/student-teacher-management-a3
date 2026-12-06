using Microsoft.EntityFrameworkCore;
using Moq;
using StudentTeacher.Api.DTOs;
using StudentTeacher.Api.Exceptions;
using StudentTeacher.Api.Models;
using StudentTeacher.Api.Repositories;
using StudentTeacher.Api.Services;
using Xunit;

namespace StudentTeacher.Tests;

/// <summary>Unit tests for StudentService. The repository (EF DbContext wrapper) is mocked with Moq,
/// so no database is touched. Pattern: Arrange - Act - Assert.</summary>
public class StudentServiceTests
{
    private readonly Mock<IStudentRepository> _repo = new();
    private StudentService Sut() => new(_repo.Object);

    private static StudentRequest ValidRequest(string email = "New.Student@Example.com") =>
        new("  New Student ", new DateOnly(2005, 5, 5), " Student ", email);

    private static Student Existing(int id = 1) => new()
    {
        Id = id, Name = "Old", Designation = "Student", Email = "old@example.com", DateOfBirth = new DateOnly(2004, 1, 1)
    };

    // ---------- READ ----------
    [Fact]
    public async Task GetAll_ReturnsMappedStudents()
    {
        _repo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<Student> { Existing(1), Existing(2) });

        var result = await Sut().GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal("Old", result[0].Name);
        _repo.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsStudent()
    {
        _repo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(Existing(1));

        var result = await Sut().GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("old@example.com", result!.Email);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task GetById_InvalidId_ReturnsNull_WithoutCallingRepository(int id)
    {
        var result = await Sut().GetByIdAsync(id);

        Assert.Null(result);
        _repo.Verify(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetById_MissingStudent_ReturnsNull()
    {
        _repo.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Student?)null);

        Assert.Null(await Sut().GetByIdAsync(99));
    }

    // ---------- CREATE ----------
    [Fact]
    public async Task Create_ValidRequest_TrimsNormalizesEmailAndSaves()
    {
        Student? saved = null;
        _repo.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _repo.Setup(r => r.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()))
             .Callback<Student, CancellationToken>((s, _) => saved = s).Returns(Task.CompletedTask);

        var result = await Sut().CreateAsync(ValidRequest(), teacherId: 7);

        Assert.NotNull(saved);
        Assert.Equal("New Student", saved!.Name);
        Assert.Equal("new.student@example.com", saved.Email);
        Assert.Equal(7, saved.CreatedByTeacherId);
        Assert.Equal("Student", result.Designation);
    }

    [Fact]
    public async Task Create_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Sut().CreateAsync(null!, 1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_BlankName_ThrowsArgumentException(string name)
    {
        var request = new StudentRequest(name, new DateOnly(2005, 1, 1), "Student", "a@b.com");

        await Assert.ThrowsAsync<ArgumentException>(() => Sut().CreateAsync(request, 1));
        _repo.Verify(r => r.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_FutureDateOfBirth_ThrowsArgumentException()
    {
        var request = new StudentRequest("A", DateOnly.FromDateTime(DateTime.UtcNow.AddYears(1)), "Student", "a@b.com");

        await Assert.ThrowsAsync<ArgumentException>(() => Sut().CreateAsync(request, 1));
    }

    [Fact]
    public async Task Create_DuplicateEmail_ThrowsDuplicateEmailException()
    {
        _repo.Setup(r => r.EmailExistsAsync("new.student@example.com", It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateEmailException>(() => Sut().CreateAsync(ValidRequest(), 1));
        _repo.Verify(r => r.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_WhenDatabaseFails_PropagatesDbUpdateException()
    {
        _repo.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _repo.Setup(r => r.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()))
             .ThrowsAsync(new DbUpdateException("db failure", new Exception("inner")));

        await Assert.ThrowsAsync<DbUpdateException>(() => Sut().CreateAsync(ValidRequest(), 1));
    }

    // ---------- UPDATE ----------
    [Fact]
    public async Task Update_ExistingStudent_UpdatesFieldsAndReturnsTrue()
    {
        var student = Existing(3);
        _repo.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(student);
        _repo.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), 3, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var ok = await Sut().UpdateAsync(3, ValidRequest("updated@example.com"));

        Assert.True(ok);
        Assert.Equal("New Student", student.Name);
        Assert.Equal("updated@example.com", student.Email);
        _repo.Verify(r => r.UpdateAsync(student, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_MissingStudent_ReturnsFalse()
    {
        _repo.Setup(r => r.GetByIdAsync(42, It.IsAny<CancellationToken>())).ReturnsAsync((Student?)null);

        Assert.False(await Sut().UpdateAsync(42, ValidRequest()));
        _repo.Verify(r => r.UpdateAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Update_EmailUsedByAnotherStudent_ThrowsDuplicateEmailException()
    {
        _repo.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>())).ReturnsAsync(Existing(3));
        _repo.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), 3, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateEmailException>(() => Sut().UpdateAsync(3, ValidRequest()));
    }

    // ---------- DELETE ----------
    [Fact]
    public async Task Delete_ExistingStudent_ReturnsTrueAndRemoves()
    {
        var student = Existing(5);
        _repo.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(student);

        Assert.True(await Sut().DeleteAsync(5));
        _repo.Verify(r => r.DeleteAsync(student, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Delete_MissingStudent_ReturnsFalse()
    {
        _repo.Setup(r => r.GetByIdAsync(77, It.IsAny<CancellationToken>())).ReturnsAsync((Student?)null);

        Assert.False(await Sut().DeleteAsync(77));
    }

    [Fact]
    public async Task Delete_InvalidId_ReturnsFalse_WithoutCallingRepository()
    {
        Assert.False(await Sut().DeleteAsync(0));
        _repo.Verify(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
