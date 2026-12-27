using Microsoft.AspNetCore.Identity;
using RepairLoop.Models;

namespace RepairLoop.Helpers
{
    public class PasswordHelper
    {
        private readonly PasswordHasher<User> _passwordHasher
            = new PasswordHasher<User>();

        public string HashPassword(User user, string password)
        {
            return _passwordHasher.HashPassword(user, password);
        }

        public PasswordVerificationResult VerifyPassword(
            User user, string password)
        {
            return _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password);
        }
    }
}