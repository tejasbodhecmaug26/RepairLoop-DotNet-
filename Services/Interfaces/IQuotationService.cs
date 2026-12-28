using RepairLoop.ViewModels;

namespace RepairLoop.Services.Interfaces
{
    public interface IQuotationService
    {
        Task<QuotationCreateViewModel?> GetCreateModelAsync(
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