using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Interfaces
{
    public interface INearbyShopRepository
    {
        Task<List<NearbyShopViewModel>>
            GetApprovedShopsAsync();
    }
}