using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Implementations
{
    public class NearbyShopRepository : INearbyShopRepository
    {
        private readonly ApplicationDbContext _context;

        public NearbyShopRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<NearbyShopViewModel>>
            GetApprovedShopsAsync()
        {
            return await _context.RepairShops
                .AsNoTracking()
                .Where(s =>
                    s.VerificationStatus == "Approved" &&
                    s.Latitude.HasValue &&
                    s.Longitude.HasValue &&
                    s.Latitude >= -90 &&
                    s.Latitude <= 90 &&
                    s.Longitude >= -180 &&
                    s.Longitude <= 180 &&
                    _context.Users.Any(u =>
                        u.UserId == s.OwnerId &&
                        u.IsActive))
                .Select(s => new NearbyShopViewModel
                {
                    ShopId = s.ShopId,
                    ShopName = s.ShopName,
                    Address = s.Address,
                    City = s.City,
                    Specialization = s.Specialization,
                    Latitude = s.Latitude!.Value,
                    Longitude = s.Longitude!.Value
                })
                .ToListAsync();
        }
    }
}