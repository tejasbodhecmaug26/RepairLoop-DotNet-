using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Interfaces
{
    public interface IQuotationRepository
    {
        Task<QuotationCreateViewModel?> GetEligibleRequestAsync(
            int ownerId, int requestId);

        Task<bool> SubmitAsync(
            int ownerId, QuotationCreateViewModel model);

        Task<List<QuotationItemViewModel>>
            GetShopQuotationsAsync(int ownerId);

        Task<CustomerQuotationsViewModel?>
            GetCustomerQuotationsAsync(
                int customerId, int requestId);
    }
}