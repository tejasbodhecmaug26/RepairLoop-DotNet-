using RepairLoop.ViewModels;

namespace RepairLoop.Services.Interfaces
{
    public interface IShopRequestService
    {
        Task<ShopRequestsViewModel> GetNearbyRequestsAsync(
            int ownerId,
            int radiusKm);
    }
}