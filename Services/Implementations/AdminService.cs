using RepairLoop.Enums;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _repository;

        public AdminService(IAdminRepository repository)
        {
            _repository = repository;
        }

        // 1. Dashboard Statistics
        public async Task<AdminDashboardViewModel>
            GetDashboardStatsAsync()
        {
            return await _repository.GetDashboardStatsAsync();
        }

        // 2. Manage Users
        public async Task<List<AdminUserViewModel>>
            GetAllUsersAsync()
        {
            return await _repository.GetAllUsersAsync();
        }

        // 3. Block or Activate User
        public async Task<(bool Success, string Message)>
            UpdateUserStatusAsync(int userId, bool isActive)
        {
            var user = await _repository.GetUserByIdAsync(userId);

            if (user == null)
            {
                return (false, "User not found.");
            }

            var roles = await _repository.GetUserRolesAsync(userId);

            if (roles.Contains(UserRoleType.Admin.ToString()))
            {
                return (false, "Admin accounts cannot be modified.");
            }

            if (user.IsActive == isActive)
            {
                return (false, "User already has this status.");
            }

            bool updated = await _repository
                .UpdateUserStatusAsync(userId, isActive);

            if (!updated)
            {
                return (false, "Unable to update user status.");
            }

            return (true, isActive
                ? "User activated successfully."
                : "User blocked successfully.");
        }

        // 4. Manage Repair Shops
        public async Task<List<AdminShopViewModel>>
            GetAllShopsAsync()
        {
            return await _repository.GetAllShopsAsync();
        }

        // 5. Approve or Reject Repair Shop
        public async Task<(bool Success, string Message)>
            UpdateShopStatusAsync(int shopId, string status)
        {
            if (status != VerificationStatus.Approved.ToString()
                && status != VerificationStatus.Rejected.ToString())
            {
                return (false, "Invalid verification status.");
            }

            var shop = await _repository.GetShopByIdAsync(shopId);

            if (shop == null)
            {
                return (false, "Repair shop not found.");
            }

            if (shop.VerificationStatus == status)
            {
                return (false, "Shop already has this status.");
            }

            if (status == VerificationStatus.Approved.ToString()
                && (shop.Owner == null || !shop.Owner.IsActive))
            {
                return (false,
                    "Cannot approve a shop with an inactive or missing owner.");
            }

            bool updated = await _repository
                .UpdateShopStatusAsync(shopId, status);

            if (!updated)
            {
                return (false,
                    "Unable to update shop status. Refresh and try again.");
            }

            return (true,
                $"Repair shop {status.ToLowerInvariant()} successfully.");
        }
    }
}