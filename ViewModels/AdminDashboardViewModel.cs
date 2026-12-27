namespace RepairLoop.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalCustomers { get; set; }

        public int TotalShopOwners { get; set; }

        public int ActiveUsers { get; set; }

        public int BlockedUsers { get; set; }

        public int PendingShops { get; set; }

        public int VerifiedShops { get; set; }
    }
}