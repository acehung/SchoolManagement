using System;
using System.Collections.Generic;

namespace School.DAL.Models;

public partial class Score
{
    public int ScoreId { get; set; }

    public int StudentId { get; set; }

    public int SubjectId { get; set; }

    public double? ScoreValue { get; set; }

    public string? Term { get; set; }

    public virtual Student Student { get; set; } = null!;

    public virtual Subject Subject { get; set; } = null!;
}
