using RepairLoop.Models;

namespace RepairLoop.Repositories.Interfaces
{
    public interface IShopRepository
    {
        Task<RepairShop?> GetShopByOwnerIdAsync(int ownerId);

        Task RegisterShopAsync(RepairShop shop);
    }
}