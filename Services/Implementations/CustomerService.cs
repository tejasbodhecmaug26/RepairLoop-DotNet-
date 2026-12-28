using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public Task<CustomerDashboardViewModel>
            GetDashboardAsync(int customerId)
        {
            return _repository.GetDashboardAsync(customerId);
        }

        public Task<List<CustomerRequestViewModel>>
            GetRequestsAsync(int customerId)
        {
            return _repository.GetRequestsAsync(customerId);
        }

        public Task<CustomerRequestViewModel?>
            GetRequestAsync(int customerId, int requestId)
        {
            return _repository.GetRequestAsync(
                customerId, requestId);
        }

        private RepairRequest MapRequest(
            int customerId, RepairRequestViewModel model)
        {
            return new RepairRequest
            {
                CustomerId = customerId,
                DeviceType = model.DeviceType.Trim(),
                Brand = model.Brand.Trim(),
                DeviceModel = model.DeviceModel.Trim(),
                IssueType = model.IssueType.Trim(),
                Description = model.Description.Trim(),
                City = model.City.Trim(),
                PinCode = model.PinCode.Trim(),
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                Status = "Open",
                CreatedAt = DateTime.UtcNow
            };
        }

        public async Task CreateRequestAsync(
            int customerId, RepairRequestViewModel model)
        {
            var request = MapRequest(customerId, model);

            await _repository.CreateRequestAsync(request);
        }

        public async Task<bool> UpdateRequestAsync(
            int customerId, int requestId,
            RepairRequestViewModel model)
        {
            var request = MapRequest(customerId, model);

            request.RequestId = requestId;

            return await _repository.UpdateRequestAsync(request);
        }

        public Task<bool> CancelRequestAsync(
            int customerId, int requestId)
        {
            return _repository.CancelRequestAsync(
                customerId, requestId);
        }
    }
}