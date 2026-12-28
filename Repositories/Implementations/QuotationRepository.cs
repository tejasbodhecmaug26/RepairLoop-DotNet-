using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Helpers;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.ViewModels;
using System.Data;

namespace RepairLoop.Repositories.Implementations
{
    public class QuotationRepository : IQuotationRepository
    {
        private readonly ApplicationDbContext _context;

        public QuotationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<QuotationCreateViewModel?>
            GetEligibleRequestAsync(int ownerId, int requestId)
        {
            var shop = await _context.RepairShops
                .AsNoTracking()
                .Where(s =>
                    s.OwnerId == ownerId &&
                    s.VerificationStatus == "Approved" &&
                    _context.Users.Any(u =>
                        u.UserId == ownerId &&
                        u.IsActive))
                .OrderBy(s => s.ShopId)
                .FirstOrDefaultAsync();

            if (shop == null)
                return null;

            var request = await _context.RepairRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(r =>
                    r.RequestId == requestId &&
                    r.Status == "Open" &&
                    _context.Users.Any(u =>
                        u.UserId == r.CustomerId &&
                        u.IsActive));

            if (request == null)
                return null;

            if (!HasValidLocation(
                    shop.Latitude, shop.Longitude) ||
                !HasValidLocation(
                    request.Latitude, request.Longitude))
            {
                return null;
            }

            double distance = DistanceHelper.CalculateKm(
                shop.Latitude!.Value,
                shop.Longitude!.Value,
                request.Latitude!.Value,
                request.Longitude!.Value);

            if (distance > 50)
                return null;

            bool alreadyQuoted = await _context.Quotations
                .AnyAsync(q =>
                    q.RequestId == requestId &&
                    q.ShopId == shop.ShopId);

            if (alreadyQuoted)
                return null;

            return new QuotationCreateViewModel
            {
                RequestId = request.RequestId,
                ShopId = shop.ShopId,

                DeviceName =
                    request.Brand + " " + request.DeviceModel,

                IssueType = request.IssueType
            };
        }

        private static bool HasValidLocation(
            double? latitude, double? longitude)
        {
            return latitude is >= -90 and <= 90 &&
                   longitude is >= -180 and <= 180;
        }

        public async Task<bool> SubmitAsync(
            int ownerId, QuotationCreateViewModel model)
        {
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var target = await GetEligibleRequestAsync(
                    ownerId, model.RequestId);

                if (target == null)
                    return false;

                var quotation = new Quotation
                {
                    RequestId = target.RequestId,
                    ShopId = target.ShopId,
                    Price = model.Price,
                    EstimatedDays = model.EstimatedDays,
                    WarrantyDays = model.WarrantyDays,
                    Remarks = model.Remarks?.Trim() ?? "",
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Quotations.Add(quotation);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return true;
            }
            catch (SqlException ex)
                when (ex.Number == 1205)
            {
                return false;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sql &&
                    (sql.Number == 1205 ||
                     sql.Number == 2601 ||
                     sql.Number == 2627))
            {
                return false;
            }
        }

        private IQueryable<QuotationItemViewModel>
            QuotationQuery(
                int? ownerId = null,
                int? customerId = null,
                int? requestId = null)
        {
            var query =
                from q in _context.Quotations.AsNoTracking()

                join r in _context.RepairRequests.AsNoTracking()
                    on q.RequestId equals r.RequestId

                join s in _context.RepairShops.AsNoTracking()
                    on q.ShopId equals s.ShopId

                join u in _context.Users.AsNoTracking()
                    on s.OwnerId equals u.UserId

                select new { q, r, s, u };

            if (ownerId.HasValue)
                query = query.Where(x =>
                    x.s.OwnerId == ownerId.Value);

            if (customerId.HasValue)
                query = query.Where(x =>
                    x.r.CustomerId == customerId.Value);

            if (requestId.HasValue)
                query = query.Where(x =>
                    x.r.RequestId == requestId.Value);

            return query.Select(x =>
                new QuotationItemViewModel
                {
                    QuotationId = x.q.QuotationId,
                    RequestId = x.q.RequestId,
                    ShopName = x.s.ShopName,

                    DeviceName =
                        x.r.Brand + " " + x.r.DeviceModel,

                    Price = x.q.Price,
                    EstimatedDays = x.q.EstimatedDays,
                    WarrantyDays = x.q.WarrantyDays,
                    Remarks = x.q.Remarks,
                    Status = x.q.Status,
                    CreatedAt = x.q.CreatedAt,

                    ShopAvailable =
                        x.s.VerificationStatus == "Approved" &&
                        x.u.IsActive
                });
        }

        public async Task<List<QuotationItemViewModel>>
            GetShopQuotationsAsync(int ownerId)
        {
            return await QuotationQuery(ownerId: ownerId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();
        }

        public async Task<CustomerQuotationsViewModel?>
            GetCustomerQuotationsAsync(
                int customerId, int requestId)
        {
            var model = await _context.RepairRequests
                .AsNoTracking()
                .Where(r =>
                    r.CustomerId == customerId &&
                    r.RequestId == requestId)
                .Select(r => new CustomerQuotationsViewModel
                {
                    RequestId = r.RequestId,

                    DeviceName =
                        r.Brand + " " + r.DeviceModel,

                    RequestStatus = r.Status
                })
                .FirstOrDefaultAsync();

            if (model == null)
                return null;

            model.Quotations = await QuotationQuery(
                    customerId: customerId,
                    requestId: requestId)
                .OrderBy(q => q.Price)
                .ToListAsync();

            return model;
        }
    }
}