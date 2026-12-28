using RepairLoop.Models;
using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<CustomerDashboardViewModel>
            GetDashboardAsync(int customerId);

        Task<List<CustomerRequestViewModel>>
            GetRequestsAsync(int customerId);

        Task<CustomerRequestViewModel?>
            GetRequestAsync(int customerId, int requestId);

        Task CreateRequestAsync(RepairRequest request);

        Task<bool> UpdateRequestAsync(RepairRequest request);

        Task<bool> CancelRequestAsync(
            int customerId, int requestId);
    }
}