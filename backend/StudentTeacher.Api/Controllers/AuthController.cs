using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentTeacher.Api.DTOs;
using StudentTeacher.Api.Exceptions;
using StudentTeacher.Api.Services;

namespace StudentTeacher.Api.Controllers;

[ApiController, Route("api/[controller]")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken ct)
    {
        try
        {
            return Ok(await auth.RegisterAsync(request, ct));
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (DuplicateEmailException) { return Conflict(new { message = "Email is already registered." }); }
        catch (DbUpdateException) { return StatusCode(500, new { message = "A database error occurred." }); }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await auth.LoginAsync(request, ct);
        return result is null ? Unauthorized(new { message = "Invalid email or password." }) : Ok(result);
    }
}
