namespace RepairLoop.ViewModels
{
    public class ShopRequestsViewModel
    {
        public string ShopName { get; set; } = "";

        public bool IsAvailable { get; set; }

        public string Message { get; set; } = "";

        public int RadiusKm { get; set; } = 10;

        public List<ShopRequestItemViewModel> Requests { get; set; }
            = new List<ShopRequestItemViewModel>();
    }

    public class ShopRequestItemViewModel
    {
        public int RequestId { get; set; }

        public string DeviceType { get; set; } = "";

        public string Brand { get; set; } = "";

        public string DeviceModel { get; set; } = "";

        public string IssueType { get; set; } = "";

        public string Description { get; set; } = "";

        public string City { get; set; } = "";

        public double DistanceKm { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool AlreadyQuoted { get; set; }
    }

    public class ShopRequestCandidate
    {
        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public ShopRequestItemViewModel Item { get; set; }
            = new ShopRequestItemViewModel();
    }
}