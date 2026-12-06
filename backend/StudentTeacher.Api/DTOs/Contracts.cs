using System.ComponentModel.DataAnnotations;

namespace StudentTeacher.Api.DTOs;

public record RegisterRequest(
    [Required, MaxLength(120)] string Name,
    DateOnly DateOfBirth,
    [Required, MaxLength(100)] string Designation,
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MinLength(8), MaxLength(100)] string Password,
    [Required] string Role);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record AuthResponse(string Token, string Name, string Email, string Role);

public record StudentRequest(
    [Required, MaxLength(120)] string Name,
    DateOnly DateOfBirth,
    [Required, MaxLength(100)] string Designation,
    [Required, EmailAddress, MaxLength(256)] string Email);

public record StudentResponse(int Id, string Name, DateOnly DateOfBirth, string Designation, string Email);
