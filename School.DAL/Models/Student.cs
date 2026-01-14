using System;
using System.Collections.Generic;

namespace School.DAL.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string FullName { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    public string? Sex { get; set; }

    public string? Address { get; set; }

    public int? ClassId { get; set; }

    public virtual Class? Class { get; set; }

    public virtual ICollection<Score> Scores { get; set; } = new List<Score>();
}
