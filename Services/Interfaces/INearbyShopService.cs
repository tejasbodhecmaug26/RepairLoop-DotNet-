using RepairLoop.ViewModels;

namespace RepairLoop.Services.Interfaces
{
    public interface INearbyShopService
    {
        Task<List<NearbyShopViewModel>> FindNearbyAsync(
            double latitude,
            double longitude,
            int radiusKm);
    }
}