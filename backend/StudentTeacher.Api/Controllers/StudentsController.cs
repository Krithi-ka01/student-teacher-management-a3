using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentTeacher.Api.DTOs;
using StudentTeacher.Api.Exceptions;
using StudentTeacher.Api.Services;

namespace StudentTeacher.Api.Controllers;

/// <summary>Any signed-in user may READ; only Teachers may Create / Update / Delete.</summary>
[ApiController, Route("api/[controller]"), Authorize]
public class StudentsController(IStudentService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StudentResponse>>> GetAll(CancellationToken ct) =>
        Ok(await service.GetAllAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponse>> Get(int id, CancellationToken ct)
    {
        var s = await service.GetByIdAsync(id, ct);
        return s is null ? NotFound() : Ok(s);
    }

    [HttpPost, Authorize(Roles = "Teacher")]
    public async Task<ActionResult<StudentResponse>> Create(StudentRequest request, CancellationToken ct)
    {
        try
        {
            int? teacherId = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
            var created = await service.CreateAsync(request, teacherId, ct);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (DuplicateEmailException) { return Conflict(new { message = "Student email already exists." }); }
        catch (DbUpdateException) { return StatusCode(500, new { message = "A database error occurred." }); }
    }

    [HttpPut("{id:int}"), Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Update(int id, StudentRequest request, CancellationToken ct)
    {
        try
        {
            return await service.UpdateAsync(id, request, ct) ? NoContent() : NotFound();
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (DuplicateEmailException) { return Conflict(new { message = "Student email already exists." }); }
        catch (DbUpdateException) { return StatusCode(500, new { message = "A database error occurred." }); }
    }

    [HttpDelete("{id:int}"), Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        try
        {
            return await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
        }
        catch (DbUpdateException) { return StatusCode(500, new { message = "A database error occurred." }); }
    }
}
