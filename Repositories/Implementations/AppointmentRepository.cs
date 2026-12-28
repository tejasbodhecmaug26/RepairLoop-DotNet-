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
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly ApplicationDbContext _context;

        public AppointmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        private class BookingTarget
        {
            public Quotation Quotation { get; set; } = null!;

            public RepairRequest Request { get; set; } = null!;

            public RepairShop Shop { get; set; } = null!;
        }

        private IQueryable<BookingTarget> EligibleQuotes(
            int customerId, int quotationId)
        {
            return
                from q in _context.Quotations

                join r in _context.RepairRequests
                    on q.RequestId equals r.RequestId

                join s in _context.RepairShops
                    on q.ShopId equals s.ShopId

                join u in _context.Users
                    on s.OwnerId equals u.UserId

                where q.QuotationId == quotationId &&
                      r.CustomerId == customerId &&
                      r.Status == "Open" &&
                      q.Status == "Pending" &&
                      s.VerificationStatus == "Approved" &&
                      u.IsActive &&
                      _context.Users.Any(c =>
                          c.UserId == customerId &&
                          c.IsActive) &&
                      !_context.Appointments.Any(a =>
                          a.QuotationId == q.QuotationId)

                select new BookingTarget
                {
                    Quotation = q,
                    Request = r,
                    Shop = s
                };
        }

        public async Task<AppointmentBookingViewModel?>
            GetBookingModelAsync(
                int customerId, int quotationId)
        {
            return await EligibleQuotes(customerId, quotationId)
                .Select(x => new AppointmentBookingViewModel
                {
                    QuotationId = x.Quotation.QuotationId,
                    ShopName = x.Shop.ShopName,

                    DeviceName =
                        x.Request.Brand + " " +
                        x.Request.DeviceModel,

                    Price = x.Quotation.Price
                })
                .FirstOrDefaultAsync();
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

        public Task<bool> BookAsync(
            int customerId, AppointmentBookingViewModel model)
        {
            return InTransactionAsync(async () =>
            {
                if (!model.AppointmentDate.HasValue ||
                    !model.AppointmentTime.HasValue)
                    return false;

                var date = model.AppointmentDate.Value;
                var time = model.AppointmentTime.Value;

                if (AppointmentRules.GetValidationError(
                    date, time) != null)
                    return false;

                var target = await EligibleQuotes(
                        customerId, model.QuotationId)
                    .FirstOrDefaultAsync();

                if (target == null)
                    return false;

                bool existingBooking = await (
                    from a in _context.Appointments

                    join q in _context.Quotations
                        on a.QuotationId equals q.QuotationId

                    where q.RequestId ==
                          target.Request.RequestId &&
                          (a.BookingStatus == "Pending" ||
                           a.BookingStatus == "Accepted" ||
                           a.BookingStatus == "Completed")

                    select a.AppointmentId
                ).AnyAsync();

                if (existingBooking)
                    return false;

                bool slotTaken = await (
                    from a in _context.Appointments

                    join q in _context.Quotations
                        on a.QuotationId equals q.QuotationId

                    where q.ShopId == target.Shop.ShopId &&
                          a.AppointmentDate == date &&
                          a.AppointmentTime == time &&
                          (a.BookingStatus == "Pending" ||
                           a.BookingStatus == "Accepted")

                    select a.AppointmentId
                ).AnyAsync();

                if (slotTaken)
                    return false;

                var appointment = new Appointment
                {
                    QuotationId =
                        target.Quotation.QuotationId,

                    AppointmentDate = date,
                    AppointmentTime = time,

                    BookingStatus = "Pending",
                    RepairStatus = "NotStarted",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Appointments.Add(appointment);

                target.Quotation.Status = "Accepted";
                target.Request.Status = "Booked";

                return true;
            });
        }

        private IQueryable<AppointmentItemViewModel>
            AppointmentQuery(
                int? customerId = null,
                int? ownerId = null)
        {
            var query =
                from a in _context.Appointments.AsNoTracking()

                join q in _context.Quotations.AsNoTracking()
                    on a.QuotationId equals q.QuotationId

                join r in _context.RepairRequests.AsNoTracking()
                    on q.RequestId equals r.RequestId

                join s in _context.RepairShops.AsNoTracking()
                    on q.ShopId equals s.ShopId

                join u in _context.Users.AsNoTracking()
                    on s.OwnerId equals u.UserId

                join c in _context.Users.AsNoTracking()
                    on r.CustomerId equals c.UserId

                select new { a, q, r, s, u, c };

            if (customerId.HasValue)
                query = query.Where(x =>
                    x.r.CustomerId == customerId.Value);

            if (ownerId.HasValue)
                query = query.Where(x =>
                    x.s.OwnerId == ownerId.Value);

            return query.Select(x =>
                new AppointmentItemViewModel
                {
                    AppointmentId = x.a.AppointmentId,
                    RequestId = x.r.RequestId,
                    ShopName = x.s.ShopName,

                    DeviceName =
                        x.r.Brand + " " + x.r.DeviceModel,

                    Price = x.q.Price,

                    AppointmentDate = x.a.AppointmentDate,
                    AppointmentTime = x.a.AppointmentTime,

                    BookingStatus = x.a.BookingStatus,
                    RepairStatus = x.a.RepairStatus,

                    CancellationReason =
                        x.a.CancellationReason,

                    ShopAvailable =
                        x.s.VerificationStatus == "Approved" &&
                        x.u.IsActive,

                    CustomerActive = x.c.IsActive
                });
        }

        public async Task<List<AppointmentItemViewModel>>
            GetCustomerAppointmentsAsync(int customerId)
        {
            return await AppointmentQuery(
                    customerId: customerId)
                .OrderByDescending(a => a.AppointmentId)
                .ToListAsync();
        }

        public async Task<List<AppointmentItemViewModel>>
            GetShopAppointmentsAsync(int ownerId)
        {
            return await AppointmentQuery(ownerId: ownerId)
                .OrderByDescending(a => a.AppointmentId)
                .ToListAsync();
        }

        private Task<bool> ChangePendingAsync(
            int userId,
            int appointmentId,
            bool isCustomer,
            string newStatus)
        {
            return InTransactionAsync(async () =>
            {
                var target = await (
                    from a in _context.Appointments

                    join q in _context.Quotations
                        on a.QuotationId equals q.QuotationId

                    join r in _context.RepairRequests
                        on q.RequestId equals r.RequestId

                    join s in _context.RepairShops
                        on q.ShopId equals s.ShopId

                    join u in _context.Users
                        on s.OwnerId equals u.UserId

                    join c in _context.Users
                        on r.CustomerId equals c.UserId

                    where a.AppointmentId == appointmentId &&
                          a.BookingStatus == "Pending" &&
                          a.RepairStatus == "NotStarted"

                    select new { a, q, r, s, u, c }
                ).FirstOrDefaultAsync();

                if (target == null)
                    return false;

                if (isCustomer)
                {
                    if (target.r.CustomerId != userId ||
                        newStatus != "Cancelled")
                        return false;
                }
                else
                {
                    if (target.s.OwnerId != userId ||
                        (newStatus != "Accepted" &&
                         newStatus != "Rejected"))
                        return false;
                }

                if (target.r.Status != "Booked" ||
                    target.q.Status != "Accepted")
                    return false;

                if (newStatus == "Accepted")
                {
                    if (target.s.VerificationStatus != "Approved" ||
                        !target.u.IsActive ||
                        !target.c.IsActive ||
                        !AppointmentRules.IsFuture(
                            target.a.AppointmentDate,
                            target.a.AppointmentTime))
                        return false;

                    target.a.BookingStatus = "Accepted";

                    var otherQuotations =
                        await _context.Quotations
                            .Where(q =>
                                q.RequestId ==
                                    target.r.RequestId &&
                                q.QuotationId !=
                                    target.q.QuotationId &&
                                q.Status == "Pending")
                            .ToListAsync();

                    foreach (var quotation in otherQuotations)
                    {
                        quotation.Status = "Rejected";
                    }
                }
                else
                {
                    target.a.BookingStatus = newStatus;

                    target.a.CancellationReason =
                        isCustomer
                            ? "Cancelled by customer."
                            : "Rejected by shop owner.";

                    target.q.Status = "Rejected";
                    target.r.Status = "Open";
                }

                return true;
            });
        }

        public Task<bool> AcceptAsync(
            int ownerId, int appointmentId)
        {
            return ChangePendingAsync(
                ownerId, appointmentId, false, "Accepted");
        }

        public Task<bool> RejectAsync(
            int ownerId, int appointmentId)
        {
            return ChangePendingAsync(
                ownerId, appointmentId, false, "Rejected");
        }

        public Task<bool> CancelAsync(
            int customerId, int appointmentId)
        {
            return ChangePendingAsync(
                customerId, appointmentId, true, "Cancelled");
        }
    }
}