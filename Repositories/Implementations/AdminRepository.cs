using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Enums;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Implementations
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Dashboard Statistics
        public async Task<AdminDashboardViewModel>
            GetDashboardStatsAsync()
        {
            var nonAdminUsers = _context.Users
                .Where(u => !_context.UserRoles.Any(ur =>
                    ur.UserId == u.UserId &&
                    ur.RoleId == (int)UserRoleType.Admin));

            return new AdminDashboardViewModel
            {
                TotalCustomers = await _context.UserRoles
                    .CountAsync(ur =>
                        ur.RoleId == (int)UserRoleType.Customer),

                TotalShopOwners = await _context.UserRoles
                    .CountAsync(ur =>
                        ur.RoleId == (int)UserRoleType.ShopOwner),

                ActiveUsers = await nonAdminUsers
                    .CountAsync(u => u.IsActive),

                BlockedUsers = await nonAdminUsers
                    .CountAsync(u => !u.IsActive),

                PendingShops = await _context.RepairShops
                    .CountAsync(s => s.VerificationStatus ==
                        VerificationStatus.Pending.ToString()),

                VerifiedShops = await _context.RepairShops
                    .CountAsync(s => s.VerificationStatus ==
                        VerificationStatus.Approved.ToString())
            };
        }

        // 2. Get All Non-Admin Users
        public async Task<List<AdminUserViewModel>>
            GetAllUsersAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => !_context.UserRoles.Any(ur =>
                    ur.UserId == u.UserId &&
                    ur.RoleId == (int)UserRoleType.Admin))
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new AdminUserViewModel
                {
                    UserId = u.UserId,
                    Name = u.Name,
                    Email = u.Email,
                    MobileNumber = u.MobileNumber,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,

                    Roles = _context.UserRoles
                        .Where(ur => ur.UserId == u.UserId)
                        .Select(ur => ur.Role.RoleName)
                        .ToList()
                })
                .ToListAsync();
        }

        // 3. Find User by ID
        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);
        }

        // 4. Get User Roles
        public async Task<List<string>> GetUserRolesAsync(
            int userId)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.Role.RoleName)
                .ToListAsync();
        }

        // 5. Block or Activate User
        public async Task<bool> UpdateUserStatusAsync(
            int userId, bool isActive)
        {
            int affectedRows = await _context.Users
                .Where(u => u.UserId == userId &&
                    !_context.UserRoles.Any(ur =>
                        ur.UserId == u.UserId &&
                        ur.RoleId == (int)UserRoleType.Admin))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(u => u.IsActive, isActive));

            return affectedRows > 0;
        }

        // 6. Get All Repair Shops
        public async Task<List<AdminShopViewModel>>
            GetAllShopsAsync()
        {
            return await _context.RepairShops
                .AsNoTracking()
                .OrderByDescending(s => s.ShopId)
                .Select(s => new AdminShopViewModel
                {
                    ShopId = s.ShopId,
                    OwnerId = s.OwnerId,
                    ShopName = s.ShopName,

                    OwnerName = s.Owner != null
                        ? s.Owner.Name : "Unknown",

                    OwnerEmail = s.Owner != null
                        ? s.Owner.Email : string.Empty,

                    IsOwnerActive = s.Owner != null
                        && s.Owner.IsActive,

                    MobileNumber = s.MobileNumber,
                    Address = s.Address,
                    City = s.City,
                    State = s.State,
                    PinCode = s.PinCode,
                    Latitude = s.Latitude,
                    Longitude = s.Longitude,
                    Specialization = s.Specialization,
                    Description = s.Description,
                    VerificationStatus = s.VerificationStatus
                })
                .ToListAsync();
        }

        // 7. Find Shop by ID
        public async Task<RepairShop?> GetShopByIdAsync(
            int shopId)
        {
            return await _context.RepairShops
                .AsNoTracking()
                .Include(s => s.Owner)
                .FirstOrDefaultAsync(s => s.ShopId == shopId);
        }

        // 8. Approve or Reject Shop
        public async Task<bool> UpdateShopStatusAsync(
            int shopId, string status)
        {
            string approved =
                VerificationStatus.Approved.ToString();

            string rejected =
                VerificationStatus.Rejected.ToString();

            if (status != approved && status != rejected)
            {
                return false;
            }

            int affectedRows = await _context.RepairShops
                .Where(s => s.ShopId == shopId
                    && s.VerificationStatus != status
                    && (status != approved ||
                        (s.Owner != null && s.Owner.IsActive)))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(s => s.VerificationStatus, status));

            return affectedRows > 0;
        }
    }
}