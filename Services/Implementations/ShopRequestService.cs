using RepairLoop.Helpers;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class ShopRequestService
        : IShopRequestService
    {
        private readonly IShopRequestRepository _repository;

        public ShopRequestService(
            IShopRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<ShopRequestsViewModel>
            GetNearbyRequestsAsync(
                int ownerId,
                int radiusKm)
        {
            var model = new ShopRequestsViewModel
            {
                RadiusKm = radiusKm
            };

            var shop = await _repository
                .GetApprovedShopAsync(ownerId);

            if (shop == null)
            {
                model.Message =
                    "An approved repair shop with a valid location is required.";

                return model;
            }

            model.ShopName = shop.ShopName;
            model.IsAvailable = true;

            var candidates = await _repository
                .GetOpenRequestsAsync(shop.ShopId);

            foreach (var candidate in candidates)
            {
                candidate.Item.DistanceKm =
                    DistanceHelper.CalculateKm(
                        shop.Latitude!.Value,
                        shop.Longitude!.Value,
                        candidate.Latitude,
                        candidate.Longitude);
            }

            model.Requests = candidates
                .Select(c => c.Item)
                .Where(r => r.DistanceKm <= radiusKm)
                .OrderBy(r => r.DistanceKm)
                .ToList();

            return model;
        }
    }
}