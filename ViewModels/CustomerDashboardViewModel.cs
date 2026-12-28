namespace RepairLoop.ViewModels
{
    public class CustomerDashboardViewModel
    {
        public string CustomerName { get; set; } = "";

        public int TotalRequests { get; set; }

        public int OpenRequests { get; set; }

        public int BookedRequests { get; set; }

        public int CompletedRequests { get; set; }

        public int CancelledRequests { get; set; }
    }
}