using System;
using System.Collections.Generic;

namespace School.DAL.Models;

public partial class Class
{
    public int ClassId { get; set; }

    public string ClassName { get; set; } = null!;

    public int? GradeLevel { get; set; }

    public string? SchoolYear { get; set; }

    public int? HomeroomTeacherId { get; set; }

    public virtual Teacher? HomeroomTeacher { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
