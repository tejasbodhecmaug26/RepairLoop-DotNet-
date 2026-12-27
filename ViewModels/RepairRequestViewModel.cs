using System.ComponentModel.DataAnnotations;

namespace RepairLoop.ViewModels
{
    public class RepairRequestViewModel
    {
        [Required(ErrorMessage = "Select device type")]
        [StringLength(50)]
        [Display(Name = "Device Type")]
        public string DeviceType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select device brand")]
        [StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter device model")]
        [StringLength(100)]
        [Display(Name = "Device Model")]
        public string DeviceModel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select issue type")]
        [StringLength(100)]
        [Display(Name = "Issue Type")]
        public string IssueType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Describe your device problem")]
        [StringLength(1000, MinimumLength = 10,
            ErrorMessage = "Description must contain 10 to 1000 characters")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select your city")]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter PIN code")]
        [StringLength(6)]
        [RegularExpression(@"^[1-9][0-9]{5}$",
            ErrorMessage = "Enter a valid 6-digit PIN code")]
        [Display(Name = "PIN Code")]
        public string PinCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select your location")]
        [Range(-90.0, 90.0,
            ErrorMessage = "Invalid latitude")]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "Select your location")]
        [Range(-180.0, 180.0,
            ErrorMessage = "Invalid longitude")]
        public double? Longitude { get; set; }
    }
}