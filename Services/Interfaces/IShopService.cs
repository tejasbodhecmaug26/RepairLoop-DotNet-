using RepairLoop.ViewModels;

namespace RepairLoop.Services.Interfaces
{
    public interface IShopService
    {
        Task<ShopDashboardViewModel> GetDashboardAsync(
            int ownerId, string ownerName);

        Task<(bool Success, string Message)> RegisterShopAsync(
            int ownerId, RepairShopViewModel model);
    }
}