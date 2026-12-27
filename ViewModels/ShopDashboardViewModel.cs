namespace RepairLoop.ViewModels
{
    public class ShopDashboardViewModel
    {
        public string OwnerName { get; set; } = string.Empty;

        public bool HasShop { get; set; }

        public int? ShopId { get; set; }

        public string? ShopName { get; set; }

        public string? City { get; set; }

        public string? VerificationStatus { get; set; }

        public int NearbyRequests { get; set; }

        public int TotalQuotations { get; set; }

        public int PendingAppointments { get; set; }

        public int ActiveRepairs { get; set; }

        public int CompletedRepairs { get; set; }

        public bool IsShopApproved =>
            HasShop && VerificationStatus == "Approved";
    }
}