namespace RepairLoop.ViewModels
{
    public class AdminShopViewModel
    {
        public int ShopId { get; set; }

        public int OwnerId { get; set; }

        public string ShopName { get; set; } = string.Empty;

        public string OwnerName { get; set; } = string.Empty;

        public string OwnerEmail { get; set; } = string.Empty;

        public bool IsOwnerActive { get; set; }

        public string MobileNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string PinCode { get; set; } = string.Empty;

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string Specialization { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string VerificationStatus { get; set; } = string.Empty;
    }
}