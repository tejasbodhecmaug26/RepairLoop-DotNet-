using RepairLoop.Models;

namespace RepairLoop.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        Task<bool> EmailExistsAsync(string email);

        Task<User?> GetUserByEmailAsync(string email);

        Task<List<string>> GetUserRolesAsync(int userId);

        Task RegisterUserAsync(User user, int roleId);

        Task UpdatePasswordHashAsync(
            int userId, string passwordHash);
    }
}