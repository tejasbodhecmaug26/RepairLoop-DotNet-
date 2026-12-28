using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Implementations
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<CustomerDashboardViewModel>
            GetDashboardAsync(int customerId)
        {
            var counts = await _context.RepairRequests
                .Where(r => r.CustomerId == customerId)
                .GroupBy(r => r.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            return new CustomerDashboardViewModel
            {
                TotalRequests = counts.Values.Sum(),

                OpenRequests =
                    counts.GetValueOrDefault("Open"),

                BookedRequests =
                    counts.GetValueOrDefault("Booked"),

                CompletedRequests =
                    counts.GetValueOrDefault("Completed"),

                CancelledRequests =
                    counts.GetValueOrDefault("Cancelled")
            };
        }

        private IQueryable<int> ProtectedRequestIds()
        {
            return from a in _context.Appointments

                   join q in _context.Quotations
                       on a.QuotationId equals q.QuotationId

                   where a.BookingStatus != "Rejected"
                       && a.BookingStatus != "Cancelled"

                   select q.RequestId;
        }

        private IQueryable<CustomerRequestViewModel>
            RequestQuery(int customerId)
        {
            var protectedIds = ProtectedRequestIds();

            return _context.RepairRequests
                .AsNoTracking()
                .Where(r => r.CustomerId == customerId)
                .Select(r => new CustomerRequestViewModel
                {
                    RequestId = r.RequestId,

                    DeviceType = r.DeviceType,

                    Brand = r.Brand,

                    DeviceModel = r.DeviceModel,

                    IssueType = r.IssueType,

                    Description = r.Description,

                    City = r.City,

                    PinCode = r.PinCode,

                    Latitude = r.Latitude,

                    Longitude = r.Longitude,

                    Status = r.Status,

                    CreatedAt = r.CreatedAt,

                    QuotationCount = _context.Quotations
                        .Count(q => q.RequestId == r.RequestId),

                    HasLiveQuotation = _context.Quotations
                        .Any(q => q.RequestId == r.RequestId
                            && q.Status != "Rejected"),

                    HasLiveAppointment =
                        protectedIds.Contains(r.RequestId)
                });
        }

        public Task<List<CustomerRequestViewModel>>
            GetRequestsAsync(int customerId)
        {
            return RequestQuery(customerId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public Task<CustomerRequestViewModel?>
            GetRequestAsync(int customerId, int requestId)
        {
            return RequestQuery(customerId)
                .FirstOrDefaultAsync(
                    r => r.RequestId == requestId);
        }

        public async Task CreateRequestAsync(
            RepairRequest request)
        {
            _context.RepairRequests.Add(request);

            await _context.SaveChangesAsync();
        }

        private IQueryable<RepairRequest>
            OpenRequest(int customerId, int requestId)
        {
            var protectedIds = ProtectedRequestIds();

            return _context.RepairRequests.Where(r =>
                r.CustomerId == customerId
                && r.RequestId == requestId
                && r.Status == "Open"
                && !protectedIds.Contains(r.RequestId));
        }

        public async Task<bool> UpdateRequestAsync(
            RepairRequest request)
        {
            int changed = await OpenRequest(
                    request.CustomerId,
                    request.RequestId)
                .Where(r => !_context.Quotations.Any(
                    q => q.RequestId == r.RequestId))
                .ExecuteUpdateAsync(setters => setters

                    .SetProperty(
                        r => r.DeviceType, request.DeviceType)

                    .SetProperty(
                        r => r.Brand, request.Brand)

                    .SetProperty(
                        r => r.DeviceModel, request.DeviceModel)

                    .SetProperty(
                        r => r.IssueType, request.IssueType)

                    .SetProperty(
                        r => r.Description, request.Description)

                    .SetProperty(
                        r => r.City, request.City)

                    .SetProperty(
                        r => r.PinCode, request.PinCode)

                    .SetProperty(
                        r => r.Latitude, request.Latitude)

                    .SetProperty(
                        r => r.Longitude, request.Longitude));

            return changed == 1;
        }

        public async Task<bool> CancelRequestAsync(
            int customerId,
            int requestId)
        {
            int changed = await OpenRequest(
                    customerId,
                    requestId)
                .Where(r => !_context.Quotations.Any(
                    q => q.RequestId == r.RequestId
                        && q.Status != "Rejected"))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        r => r.Status, "Cancelled"));

            return changed == 1;
        }
    }
}