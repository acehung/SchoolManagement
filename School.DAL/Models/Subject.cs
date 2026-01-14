using System;
using System.Collections.Generic;

namespace School.DAL.Models;

public partial class Subject
{
    public int SubjectId { get; set; }

    public string SubjectName { get; set; } = null!;

    public int? LessonCount { get; set; }

    public virtual ICollection<Score> Scores { get; set; } = new List<Score>();

    public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
}
