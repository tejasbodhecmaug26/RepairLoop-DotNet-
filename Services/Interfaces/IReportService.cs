using RepairLoop.ViewModels;

namespace RepairLoop.Services.Interfaces
{
    public interface IReportService
    {
        Task<AdminReportViewModel> GetReportAsync(
            DateOnly fromDate,
            DateOnly toDate);
    }
}