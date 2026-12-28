using RepairLoop.ViewModels;

namespace RepairLoop.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<AppointmentBookingViewModel?> GetBookingModelAsync(
            int customerId, int quotationId);

        Task<bool> BookAsync(
            int customerId, AppointmentBookingViewModel model);

        Task<List<AppointmentItemViewModel>>
            GetCustomerAppointmentsAsync(int customerId);

        Task<List<AppointmentItemViewModel>>
            GetShopAppointmentsAsync(int ownerId);

        Task<bool> AcceptAsync(int ownerId, int appointmentId);

        Task<bool> RejectAsync(int ownerId, int appointmentId);

        Task<bool> CancelAsync(int customerId, int appointmentId);
    }
}