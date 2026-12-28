namespace RepairLoop.ViewModels
{
    public class CustomerRequestViewModel
    {
        public int RequestId { get; set; }

        public string DeviceType { get; set; } = "";

        public string Brand { get; set; } = "";

        public string DeviceModel { get; set; } = "";

        public string IssueType { get; set; } = "";

        public string Description { get; set; } = "";

        public string City { get; set; } = "";

        public string PinCode { get; set; } = "";

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string Status { get; set; } = "";

        public DateTime CreatedAt { get; set; }

        public int QuotationCount { get; set; }

        public bool HasLiveQuotation { get; set; }

        public bool HasLiveAppointment { get; set; }

        public bool CanEdit =>
            Status == "Open"
            && QuotationCount == 0
            && !HasLiveAppointment;

        public bool CanCancel =>
            Status == "Open"
            && !HasLiveQuotation
            && !HasLiveAppointment;
    }
}