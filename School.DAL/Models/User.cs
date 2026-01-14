using System;
using System.Collections.Generic;

namespace School.DAL.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? FullName { get; set; }

    public string? Role { get; set; }

    public static implicit operator User(Task<User?> v)
    {
        throw new NotImplementedException();
    }
}
