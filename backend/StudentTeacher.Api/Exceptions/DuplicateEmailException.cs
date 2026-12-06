namespace StudentTeacher.Api.Exceptions;

public class DuplicateEmailException(string email) : Exception($"Email '{email}' already exists.")
{
    public string Email { get; } = email;
}
