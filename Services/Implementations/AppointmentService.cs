using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;

        public AppointmentService(
            IAppointmentRepository repository)
        {
            _repository = repository;
        }

        public Task<AppointmentBookingViewModel?>
            GetBookingModelAsync(
                int customerId, int quotationId)
        {
            return _repository.GetBookingModelAsync(
                customerId, quotationId);
        }

        public Task<bool> BookAsync(
            int customerId, AppointmentBookingViewModel model)
        {
            return _repository.BookAsync(customerId, model);
        }

        public Task<List<AppointmentItemViewModel>>
            GetCustomerAppointmentsAsync(int customerId)
        {
            return _repository.GetCustomerAppointmentsAsync(
                customerId);
        }

        public Task<List<AppointmentItemViewModel>>
            GetShopAppointmentsAsync(int ownerId)
        {
            return _repository.GetShopAppointmentsAsync(ownerId);
        }

        public Task<bool> AcceptAsync(
            int ownerId, int appointmentId)
        {
            return _repository.AcceptAsync(ownerId, appointmentId);
        }

        public Task<bool> RejectAsync(
            int ownerId, int appointmentId)
        {
            return _repository.RejectAsync(ownerId, appointmentId);
        }

        public Task<bool> CancelAsync(
            int customerId, int appointmentId)
        {
            return _repository.CancelAsync(
                customerId, appointmentId);
        }
    }
}