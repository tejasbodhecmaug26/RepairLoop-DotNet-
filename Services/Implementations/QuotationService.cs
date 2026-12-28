using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class QuotationService : IQuotationService
    {
        private readonly IQuotationRepository _repository;

        public QuotationService(IQuotationRepository repository)
        {
            _repository = repository;
        }

        public Task<QuotationCreateViewModel?>
            GetCreateModelAsync(int ownerId, int requestId)
        {
            return _repository.GetEligibleRequestAsync(
                ownerId, requestId);
        }

        public Task<bool> SubmitAsync(
            int ownerId, QuotationCreateViewModel model)
        {
            if (model.Price < 0.01m ||
                model.Price > 99999999.99m ||
                decimal.Round(model.Price, 2) != model.Price ||
                model.EstimatedDays < 1 ||
                model.EstimatedDays > 365 ||
                model.WarrantyDays < 0 ||
                model.WarrantyDays > 730 ||
                (model.Remarks?.Length ?? 0) > 500)
            {
                return Task.FromResult(false);
            }

            return _repository.SubmitAsync(ownerId, model);
        }

        public Task<List<QuotationItemViewModel>>
            GetShopQuotationsAsync(int ownerId)
        {
            return _repository.GetShopQuotationsAsync(ownerId);
        }

        public Task<CustomerQuotationsViewModel?>
            GetCustomerQuotationsAsync(
                int customerId, int requestId)
        {
            return _repository.GetCustomerQuotationsAsync(
                customerId, requestId);
        }
    }
}