using RepairLoop.Helpers;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class NearbyShopService : INearbyShopService
    {
        private readonly INearbyShopRepository _repository;

        public NearbyShopService(
            INearbyShopRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<NearbyShopViewModel>>
            FindNearbyAsync(
                double latitude,
                double longitude,
                int radiusKm)
        {
            var shops = await _repository
                .GetApprovedShopsAsync();

            foreach (var shop in shops)
            {
                shop.DistanceKm = DistanceHelper.CalculateKm(
                    latitude,
                    longitude,
                    shop.Latitude,
                    shop.Longitude);
            }

            return shops
                .Where(s => s.DistanceKm <= radiusKm)
                .OrderBy(s => s.DistanceKm)
                .ToList();
        }
    }
}