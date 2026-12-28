using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using RepairLoop.Data;
using RepairLoop.Helpers;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.ViewModels;
using System.Data;

namespace RepairLoop.Repositories.Implementations
{
    public class RepairTrackingRepository
        : IRepairTrackingRepository
    {
        private readonly ApplicationDbContext _context;

        public RepairTrackingRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        private class RepairTarget
        {
            public Appointment Appointment { get; set; } = null!;

            public Quotation Quotation { get; set; } = null!;

            public RepairRequest Request { get; set; } = null!;

            public RepairShop Shop { get; set; } = null!;
        }

        private IQueryable<RepairTarget> GetTarget(
            int ownerId, int appointmentId)
        {
            return
                from a in _context.Appointments

                join q in _context.Quotations
                    on a.QuotationId equals q.QuotationId

                join r in _context.RepairRequests
                    on q.RequestId equals r.RequestId

                join s in _context.RepairShops
                    on q.ShopId equals s.ShopId

                where a.AppointmentId == appointmentId &&
                      s.OwnerId == ownerId &&
                      a.BookingStatus == "Accepted" &&
                      q.Status == "Accepted" &&
                      r.Status == "Booked" &&
                      _context.Users.Any(u =>
                          u.UserId == ownerId &&
                          u.IsActive)

                select new RepairTarget
                {
                    Appointment = a,
                    Quotation = q,
                    Request = r,
                    Shop = s
                };
        }

        private async Task<bool> InTransactionAsync(
            Func<Task<bool>> operation)
        {
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                if (!await operation())
                    return false;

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

        public Task<bool> StartAsync(
            int ownerId, int appointmentId)
        {
            return InTransactionAsync(async () =>
            {
                var target = await GetTarget(
                        ownerId, appointmentId)
                    .FirstOrDefaultAsync();

                if (target == null ||
                    target.Appointment.RepairStatus != "NotStarted" ||
                    target.Shop.VerificationStatus != "Approved")
                {
                    return false;
                }

                target.Appointment.RepairStatus = "InProgress";

                return true;
            });
        }

        public async Task<RepairCompletionViewModel?>
            GetCompletionModelAsync(
                int ownerId, int appointmentId)
        {
            return await GetTarget(ownerId, appointmentId)
                .Where(x =>
                    x.Appointment.RepairStatus == "InProgress" &&
                    !_context.Set<RepairHistory>().Any(h =>
                        h.AppointmentId == appointmentId))
                .Select(x => new RepairCompletionViewModel
                {
                    AppointmentId =
                        x.Appointment.AppointmentId,

                    DeviceName =
                        x.Request.Brand + " " +
                        x.Request.DeviceModel,

                    ShopName = x.Shop.ShopName,
                    AgreedPrice = x.Quotation.Price,
                    FinalCost = x.Quotation.Price,
                    WarrantyDays = x.Quotation.WarrantyDays
                })
                .FirstOrDefaultAsync();
        }

        public Task<bool> CompleteAsync(
            int ownerId, RepairCompletionViewModel model)
        {
            return InTransactionAsync(async () =>
            {
                var target = await GetTarget(
                        ownerId, model.AppointmentId)
                    .FirstOrDefaultAsync();

                if (target == null ||
                    target.Appointment.RepairStatus != "InProgress")
                {
                    return false;
                }

                string details =
                    model.RepairDetails?.Trim() ?? "";

                if (details.Length < 10 ||
                    details.Length > 500 ||
                    model.FinalCost < 0.01m ||
                    model.FinalCost > target.Quotation.Price ||
                    decimal.Round(model.FinalCost, 2) != model.FinalCost)
                {
                    return false;
                }

                bool historyExists =
                    await _context.Set<RepairHistory>()
                        .AnyAsync(h =>
                            h.AppointmentId ==
                                model.AppointmentId);

                if (historyExists)
                    return false;

                DateOnly completionDate =
                    DateOnly.FromDateTime(
                        AppointmentRules.NowIndia);

                var history = new RepairHistory
                {
                    AppointmentId = model.AppointmentId,

                    RepairDetails = details,

                    FinalCost = model.FinalCost,

                    CompletedAt = DateTime.UtcNow,

                    WarrantyExpiryDate =
                        target.Quotation.WarrantyDays > 0
                            ? completionDate.AddDays(
                                target.Quotation.WarrantyDays)
                            : null
                };

                _context.Set<RepairHistory>().Add(history);

                target.Appointment.RepairStatus = "Completed";

                target.Appointment.BookingStatus = "Completed";

                target.Request.Status = "Completed";

                return true;
            });
        }

        private IQueryable<RepairHistoryItemViewModel>
            HistoryQuery(
                int? customerId = null,
                int? ownerId = null)
        {
            var query =
                from h in _context.Set<RepairHistory>()
                    .AsNoTracking()

                join a in _context.Appointments.AsNoTracking()
                    on h.AppointmentId equals a.AppointmentId

                join q in _context.Quotations.AsNoTracking()
                    on a.QuotationId equals q.QuotationId

                join r in _context.RepairRequests.AsNoTracking()
                    on q.RequestId equals r.RequestId

                join s in _context.RepairShops.AsNoTracking()
                    on q.ShopId equals s.ShopId

                select new { h, a, q, r, s };

            if (customerId.HasValue)
            {
                query = query.Where(x =>
                    x.r.CustomerId == customerId.Value);
            }

            if (ownerId.HasValue)
            {
                query = query.Where(x =>
                    x.s.OwnerId == ownerId.Value);
            }

            return query.Select(x =>
                new RepairHistoryItemViewModel
                {
                    HistoryId = x.h.HistoryId,

                    AppointmentId = x.a.AppointmentId,

                    DeviceName =
                        x.r.Brand + " " + x.r.DeviceModel,

                    ShopName = x.s.ShopName,

                    RepairDetails = x.h.RepairDetails,

                    FinalCost = x.h.FinalCost,

                    CompletedAt = x.h.CompletedAt,

                    WarrantyExpiryDate =
                        x.h.WarrantyExpiryDate
                });
        }

        public async Task<List<RepairHistoryItemViewModel>>
            GetCustomerHistoryAsync(int customerId)
        {
            return await HistoryQuery(customerId: customerId)
                .OrderByDescending(h => h.CompletedAt)
                .ToListAsync();
        }

        public async Task<List<RepairHistoryItemViewModel>>
            GetShopHistoryAsync(int ownerId)
        {
            return await HistoryQuery(ownerId: ownerId)
                .OrderByDescending(h => h.CompletedAt)
                .ToListAsync();
        }
    }
}