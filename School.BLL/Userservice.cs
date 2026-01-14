using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using School.DAL.Models;
using School.DAL;

namespace School.BLL
{
    public class Userservice
    {
        private readonly Userrepository _userRepository;

        public Userservice(Userrepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> Login(string username, string password)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return null;
            }

            try
            {
                
                var trimmedUsername = username.Trim();
                var trimmedPassword = password.Trim();
                
             
                var user = await _userRepository.GetUserByUsernameAndPasswordAsync(trimmedUsername, trimmedPassword);
                
                return user;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Login error: {ex.Message}", ex);
            }
        }
    }
}
