using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using RepairLoop.Enums;
using RepairLoop.Helpers;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _repository;
        private readonly PasswordHelper _passwordHelper;

        public AuthService(
            IAuthRepository repository,
            PasswordHelper passwordHelper)
        {
            _repository = repository;
            _passwordHelper = passwordHelper;
        }

        // Registration
        public async Task<(bool Success, string Message)>
            RegisterAsync(RegisterViewModel model)
        {
            string email = model.Email.Trim().ToLowerInvariant();

            // Allow only Customer and ShopOwner
            if (model.RoleId != (int)UserRoleType.Customer &&
                model.RoleId != (int)UserRoleType.ShopOwner)
            {
                return (false, "Invalid registration role.");
            }

            // Check duplicate email
            if (await _repository.EmailExistsAsync(email))
            {
                return (false, "Email already registered.");
            }

            // Create user
            var user = new User
            {
                Name = model.Name.Trim(),
                Email = email,
                MobileNumber = model.MobileNumber.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // Hash password
            user.PasswordHash = _passwordHelper.HashPassword(
                user, model.Password);

            // Save user and role
            try
            {
                await _repository.RegisterUserAsync(
                    user, model.RoleId);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      (sqlEx.Number == 2601 ||
                       sqlEx.Number == 2627))
            {
                return (false, "Account already exists.");
            }

            return (true, "Registration successful.");
        }

        // Login
        public async Task<(bool Success, string Message,
            User? User, List<string> Roles)>
            LoginAsync(LoginViewModel model)
        {
            string email = model.Email.Trim().ToLowerInvariant();

            var user = await _repository
                .GetUserByEmailAsync(email);

            // Check user and account status
            if (user == null || !user.IsActive)
            {
                return (false, "Invalid email or password.",
                    null, new List<string>());
            }

            // Verify password
            var result = _passwordHelper.VerifyPassword(
                user, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return (false, "Invalid email or password.",
                    null, new List<string>());
            }

            // Upgrade password hash if required
            if (result ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                string newHash = _passwordHelper.HashPassword(
                    user, model.Password);

                await _repository.UpdatePasswordHashAsync(
                    user.UserId, newHash);
            }

            // Retrieve assigned roles
            var roles = await _repository
                .GetUserRolesAsync(user.UserId);

            if (roles.Count == 0)
            {
                return (false, "Unable to sign in.",
                    null, new List<string>());
            }

            return (true, "Login successful.", user, roles);
        }
    }
}