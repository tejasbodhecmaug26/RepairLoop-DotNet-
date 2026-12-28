using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Interfaces
{
    public interface IRepairTrackingRepository
    {
        Task<bool> StartAsync(
            int ownerId, int appointmentId);

        Task<RepairCompletionViewModel?> GetCompletionModelAsync(
            int ownerId, int appointmentId);

        Task<bool> CompleteAsync(
            int ownerId, RepairCompletionViewModel model);

        Task<List<RepairHistoryItemViewModel>>
            GetCustomerHistoryAsync(int customerId);

        Task<List<RepairHistoryItemViewModel>>
            GetShopHistoryAsync(int ownerId);
    }
}