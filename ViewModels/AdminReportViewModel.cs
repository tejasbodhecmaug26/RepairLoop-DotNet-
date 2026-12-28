namespace RepairLoop.ViewModels
{
    public class AdminReportViewModel
    {
        public DateOnly FromDate { get; set; }

        public DateOnly ToDate { get; set; }

        public int TotalRequests { get; set; }

        public int TotalQuotations { get; set; }

        public int TotalAppointments { get; set; }

        public int CompletedRepairs { get; set; }

        public decimal TotalRepairValue { get; set; }

        public bool HasResults { get; set; }

        public string? ErrorMessage { get; set; }

        public List<ShopReportItemViewModel> ShopReports
        { get; set; } = new List<ShopReportItemViewModel>();
    }

    public class ShopReportItemViewModel
    {
        public int ShopId { get; set; }

        public string ShopName { get; set; } = "";

        public int CompletedRepairs { get; set; }

        public decimal TotalRepairValue { get; set; }
    }
}