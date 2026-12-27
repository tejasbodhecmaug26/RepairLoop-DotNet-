using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;

namespace RepairLoop.Repositories.Implementations
{
    public class ShopRepository : IShopRepository
    {
        private readonly ApplicationDbContext _context;

        public ShopRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RepairShop?> GetShopByOwnerIdAsync(
            int ownerId)
        {
            return await _context.RepairShops
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.OwnerId == ownerId);
        }

        public async Task RegisterShopAsync(RepairShop shop)
        {
            _context.RepairShops.Add(shop);

            await _context.SaveChangesAsync();
        }
    }
}