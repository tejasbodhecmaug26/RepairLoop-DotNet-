using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Services.Implementations
{
    public class ReportService : IReportService
    {
        private readonly IReportRepository _repository;

        public ReportService(IReportRepository repository)
        {
            _repository = repository;
        }

        public async Task<AdminReportViewModel> GetReportAsync(
            DateOnly fromDate,
            DateOnly toDate)
        {
            DateTime fromUtc = DateTime.SpecifyKind(
                fromDate.ToDateTime(TimeOnly.MinValue)
                    .AddMinutes(-330),
                DateTimeKind.Utc);

            DateTime toUtc = DateTime.SpecifyKind(
                toDate.AddDays(1)
                    .ToDateTime(TimeOnly.MinValue)
                    .AddMinutes(-330),
                DateTimeKind.Utc);

            var report = await _repository.GetReportAsync(
                fromUtc, toUtc);

            report.FromDate = fromDate;

            report.ToDate = toDate;

            return report;
        }
    }
}