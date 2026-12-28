using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Implementations
{
    public class ShopRequestRepository
        : IShopRequestRepository
    {
        private readonly ApplicationDbContext _context;

        public ShopRequestRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<RepairShop?>
            GetApprovedShopAsync(int ownerId)
        {
            return await _context.RepairShops
                .AsNoTracking()
                .Where(s =>
                    s.OwnerId == ownerId &&
                    s.VerificationStatus == "Approved" &&
                    s.Latitude.HasValue &&
                    s.Longitude.HasValue &&
                    s.Latitude >= -90 &&
                    s.Latitude <= 90 &&
                    s.Longitude >= -180 &&
                    s.Longitude <= 180 &&
                    _context.Users.Any(u =>
                        u.UserId == ownerId &&
                        u.IsActive))
                .OrderBy(s => s.ShopId)
                .FirstOrDefaultAsync();
        }

        public async Task<List<ShopRequestCandidate>>
            GetOpenRequestsAsync(int shopId)
        {
            return await _context.RepairRequests
                .AsNoTracking()
                .Where(r =>
                    r.Status == "Open" &&
                    r.Latitude.HasValue &&
                    r.Longitude.HasValue &&
                    r.Latitude >= -90 &&
                    r.Latitude <= 90 &&
                    r.Longitude >= -180 &&
                    r.Longitude <= 180 &&
                    _context.Users.Any(u =>
                        u.UserId == r.CustomerId &&
                        u.IsActive))
                .Select(r => new ShopRequestCandidate
                {
                    Latitude = r.Latitude!.Value,

                    Longitude = r.Longitude!.Value,

                    Item = new ShopRequestItemViewModel
                    {
                        RequestId = r.RequestId,
                        DeviceType = r.DeviceType,
                        Brand = r.Brand,
                        DeviceModel = r.DeviceModel,
                        IssueType = r.IssueType,
                        Description = r.Description,
                        City = r.City,
                        CreatedAt = r.CreatedAt,

                        AlreadyQuoted = _context.Quotations
                            .Any(q =>
                                q.RequestId == r.RequestId &&
                                q.ShopId == shopId)
                    }
                })
                .ToListAsync();
        }
    }
}