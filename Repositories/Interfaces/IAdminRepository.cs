using RepairLoop.Models;
using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<AdminDashboardViewModel> GetDashboardStatsAsync();

        Task<List<AdminUserViewModel>> GetAllUsersAsync();

        Task<User?> GetUserByIdAsync(int userId);

        Task<List<string>> GetUserRolesAsync(int userId);

        Task<bool> UpdateUserStatusAsync(
            int userId, bool isActive);

        Task<List<AdminShopViewModel>> GetAllShopsAsync();

        Task<RepairShop?> GetShopByIdAsync(int shopId);

        Task<bool> UpdateShopStatusAsync(
            int shopId, string status);
    }
}