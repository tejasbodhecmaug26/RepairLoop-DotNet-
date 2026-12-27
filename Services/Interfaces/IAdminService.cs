using RepairLoop.ViewModels;

namespace RepairLoop.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardViewModel> GetDashboardStatsAsync();

        Task<List<AdminUserViewModel>> GetAllUsersAsync();

        Task<(bool Success, string Message)>
            UpdateUserStatusAsync(int userId, bool isActive);

        Task<List<AdminShopViewModel>> GetAllShopsAsync();

        Task<(bool Success, string Message)>
            UpdateShopStatusAsync(int shopId, string status);
    }
}