using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class RepairTrackingService
        : IRepairTrackingService
    {
        private readonly IRepairTrackingRepository _repository;

        public RepairTrackingService(
            IRepairTrackingRepository repository)
        {
            _repository = repository;
        }

        public Task<bool> StartAsync(
            int ownerId, int appointmentId)
        {
            return _repository.StartAsync(
                ownerId, appointmentId);
        }

        public Task<RepairCompletionViewModel?>
            GetCompletionModelAsync(
                int ownerId, int appointmentId)
        {
            return _repository.GetCompletionModelAsync(
                ownerId, appointmentId);
        }

        public Task<bool> CompleteAsync(
            int ownerId, RepairCompletionViewModel model)
        {
            return _repository.CompleteAsync(
                ownerId, model);
        }

        public Task<List<RepairHistoryItemViewModel>>
            GetCustomerHistoryAsync(int customerId)
        {
            return _repository.GetCustomerHistoryAsync(
                customerId);
        }

        public Task<List<RepairHistoryItemViewModel>>
            GetShopHistoryAsync(int ownerId)
        {
            return _repository.GetShopHistoryAsync(
                ownerId);
        }
    }
}