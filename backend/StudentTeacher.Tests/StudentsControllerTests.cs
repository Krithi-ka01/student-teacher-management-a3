using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using StudentTeacher.Api.Controllers;
using StudentTeacher.Api.DTOs;
using StudentTeacher.Api.Exceptions;
using StudentTeacher.Api.Services;
using Xunit;

namespace StudentTeacher.Tests;

/// <summary>Controller tests (service mocked) + role-based access tests (Student = read, Teacher = CRUD).</summary>
public class StudentsControllerTests
{
    private readonly Mock<IStudentService> _service = new();

    private StudentsController Controller(string? userId = "7")
    {
        var controller = new StudentsController(_service.Object);
        var claims = userId is null ? Array.Empty<Claim>() : new[] { new Claim(ClaimTypes.NameIdentifier, userId) };
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity(claims, "test")) }
        };
        return controller;
    }

    private static StudentRequest Req() => new("A", new DateOnly(2005, 1, 1), "Student", "a@b.com");
    private static StudentResponse Res(int id = 1) => new(id, "A", new DateOnly(2005, 1, 1), "Student", "a@b.com");

    [Fact]
    public async Task GetAll_ReturnsOkWithStudents()
    {
        _service.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<StudentResponse> { Res() });

        var result = await Controller().GetAll(default);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Single((IReadOnlyList<StudentResponse>)ok.Value!);
    }

    [Fact]
    public async Task Get_MissingId_ReturnsNotFound()
    {
        _service.Setup(s => s.GetByIdAsync(9, It.IsAny<CancellationToken>())).ReturnsAsync((StudentResponse?)null);

        Assert.IsType<NotFoundResult>((await Controller().Get(9, default)).Result);
    }

    [Fact]
    public async Task Create_Valid_ReturnsCreatedAndPassesTeacherIdFromToken()
    {
        _service.Setup(s => s.CreateAsync(It.IsAny<StudentRequest>(), 7, It.IsAny<CancellationToken>())).ReturnsAsync(Res(10));

        var result = await Controller("7").Create(Req(), default);

        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(10, ((StudentResponse)created.Value!).Id);
        _service.Verify(s => s.CreateAsync(It.IsAny<StudentRequest>(), 7, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_DuplicateEmail_ReturnsConflict()
    {
        _service.Setup(s => s.CreateAsync(It.IsAny<StudentRequest>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DuplicateEmailException("a@b.com"));

        Assert.IsType<ConflictObjectResult>((await Controller().Create(Req(), default)).Result);
    }

    [Fact]
    public async Task Create_InvalidInput_ReturnsBadRequest()
    {
        _service.Setup(s => s.CreateAsync(It.IsAny<StudentRequest>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new ArgumentException("Name is required."));

        Assert.IsType<BadRequestObjectResult>((await Controller().Create(Req(), default)).Result);
    }

    [Fact]
    public async Task Create_DatabaseException_Returns500()
    {
        _service.Setup(s => s.CreateAsync(It.IsAny<StudentRequest>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new DbUpdateException("boom", new Exception()));

        var result = (await Controller().Create(Req(), default)).Result;

        Assert.Equal(500, Assert.IsType<ObjectResult>(result).StatusCode);
    }

    [Fact]
    public async Task Update_Success_ReturnsNoContent()
    {
        _service.Setup(s => s.UpdateAsync(1, It.IsAny<StudentRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);
        Assert.IsType<NoContentResult>(await Controller().Update(1, Req(), default));
    }

    [Fact]
    public async Task Update_Missing_ReturnsNotFound()
    {
        _service.Setup(s => s.UpdateAsync(2, It.IsAny<StudentRequest>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Assert.IsType<NotFoundResult>(await Controller().Update(2, Req(), default));
    }

    [Fact]
    public async Task Delete_Success_ReturnsNoContent_AndMissing_ReturnsNotFound()
    {
        _service.Setup(s => s.DeleteAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _service.Setup(s => s.DeleteAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        Assert.IsType<NoContentResult>(await Controller().Delete(1, default));
        Assert.IsType<NotFoundResult>(await Controller().Delete(2, default));
    }

    // ---------------- Role-based access ----------------
    // The [Authorize] attributes ARE the access rules enforced by the JWT middleware at runtime.

    [Fact]
    public void Controller_RequiresAuthentication_ForEveryEndpoint()
    {
        Assert.NotEmpty(typeof(StudentsController).GetCustomAttributes<AuthorizeAttribute>());
    }

    [Theory]
    [InlineData(nameof(StudentsController.Create))]
    [InlineData(nameof(StudentsController.Update))]
    [InlineData(nameof(StudentsController.Delete))]
    public void WriteEndpoints_AreTeacherOnly_SoStudentsCannotCallThem(string method)
    {
        var attr = typeof(StudentsController).GetMethod(method)!.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(attr);
        Assert.Equal("Teacher", attr!.Roles);
    }

    [Theory]
    [InlineData(nameof(StudentsController.GetAll))]
    [InlineData(nameof(StudentsController.Get))]
    public void ReadEndpoints_HaveNoRoleRestriction_SoStudentsAndTeachersCanRead(string method)
    {
        var attr = typeof(StudentsController).GetMethod(method)!.GetCustomAttribute<AuthorizeAttribute>();

        Assert.Null(attr?.Roles);
    }
}
