using Microsoft.AspNetCore.Identity;
using Timesheet.Application.Interfaces;
using Timesheet.Domain.Entities;

namespace Timesheet.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthService()
        {
            _passwordHasher = new PasswordHasher<User>();
        }

        public string HashPassword(string password)
        {
            var user = new User();

            return _passwordHasher.HashPassword(
                user,
                password);
        }

        public bool VerifyPassword(
            string hashedPassword,
            string providedPassword)
        {
            var user = new User();

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                hashedPassword,
                providedPassword);

            return result == PasswordVerificationResult.Success;
        }
    }
}