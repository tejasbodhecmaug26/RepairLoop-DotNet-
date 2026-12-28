using RepairLoop.Models;
using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Interfaces
{
    public interface IShopRequestRepository
    {
        Task<RepairShop?> GetApprovedShopAsync(
            int ownerId);

        Task<List<ShopRequestCandidate>>
            GetOpenRequestsAsync(int shopId);
    }
}