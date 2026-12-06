using System;
using System.Collections.Generic;

namespace StudentTeacher.Api.Models;

public partial class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public string Designation { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public int? CreatedByTeacherId { get; set; }

    public virtual User? CreatedByTeacher { get; set; }
}
