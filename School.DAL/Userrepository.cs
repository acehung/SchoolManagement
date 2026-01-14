using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using School.DAL.Models;

namespace School.DAL
{
    public class Userrepository
    {
        private readonly SchoolContext _context;

        public Userrepository(SchoolContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<User?> GetUserByUsernameAndPasswordAsync(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    return null;
                }

                return await _context.Users
                                     .FromSqlInterpolated($"SELECT * FROM USERS WHERE Username = {username} AND Password = {password}")
                                     .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetUserByUsernameAndPasswordAsync: {ex.Message}");
                throw new InvalidOperationException($"Database query error: {ex.Message}", ex);
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            try
            {
                return await _context.Users
                                     .AsNoTracking()
                                     .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetAllUsersAsync: {ex.Message}");
                throw new InvalidOperationException($"Database query error: {ex.Message}", ex);
            }
        }

        public async Task AddUserAsync(User user)
        {
            try
            {
                if (user == null)
                    throw new ArgumentNullException(nameof(user));

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in AddUserAsync: {ex.Message}");
                throw new InvalidOperationException($"Database error: {ex.Message}", ex);
            }
        }
    }
}
