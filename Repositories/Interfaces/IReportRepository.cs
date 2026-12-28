using RepairLoop.ViewModels;

namespace RepairLoop.Repositories.Interfaces
{
    public interface IReportRepository
    {
        Task<AdminReportViewModel> GetReportAsync(
            DateTime fromUtc,
            DateTime toUtc);
    }
}