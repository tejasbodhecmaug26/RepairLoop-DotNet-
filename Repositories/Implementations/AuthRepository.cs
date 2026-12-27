using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;

namespace RepairLoop.Repositories.Implementations
{
    public class AuthRepository : IAuthRepository
    {
        private readonly ApplicationDbContext _context;

        public AuthRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Check duplicate email
        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email);
        }

        // 2. Find user by email
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        // 3. Get assigned roles
        public async Task<List<string>> GetUserRolesAsync(int userId)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.Role.RoleName)
                .ToListAsync();
        }

        // 4. Register user and assign role
        public async Task RegisterUserAsync(User user, int roleId)
        {
            var userRole = new UserRole
            {
                User = user,
                RoleId = roleId
            };

            _context.Users.Add(user);
            _context.UserRoles.Add(userRole);

            await _context.SaveChangesAsync();
        }

        // 5. Upgrade password hash
        public async Task UpdatePasswordHashAsync(
            int userId, string passwordHash)
        {
            var user = await _context.Users.FindAsync(userId);

            if (user != null)
            {
                user.PasswordHash = passwordHash;

                await _context.SaveChangesAsync();
            }
        }
    }
}