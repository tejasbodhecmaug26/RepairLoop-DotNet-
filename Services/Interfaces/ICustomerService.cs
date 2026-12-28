using RepairLoop.ViewModels;

namespace RepairLoop.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDashboardViewModel>
            GetDashboardAsync(int customerId);

        Task<List<CustomerRequestViewModel>>
            GetRequestsAsync(int customerId);

        Task<CustomerRequestViewModel?>
            GetRequestAsync(int customerId, int requestId);

        Task CreateRequestAsync(
            int customerId, RepairRequestViewModel model);

        Task<bool> UpdateRequestAsync(
            int customerId, int requestId,
            RepairRequestViewModel model);

        Task<bool> CancelRequestAsync(
            int customerId, int requestId);
    }
}