using System.ComponentModel.DataAnnotations;

namespace RepairLoop.ViewModels
{
    public class RepairShopViewModel
    {
        [Required(ErrorMessage = "Enter shop name")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Shop Name")]
        public string ShopName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter mobile number")]
        [StringLength(10)]
        [RegularExpression(@"^[6-9][0-9]{9}$",
            ErrorMessage = "Enter a valid 10-digit mobile number")]
        [Display(Name = "Shop Mobile Number")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter shop address")]
        [StringLength(250, MinimumLength = 10)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select your city")]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select your state")]
        [StringLength(50)]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter PIN code")]
        [StringLength(6)]
        [RegularExpression(@"^[1-9][0-9]{5}$",
            ErrorMessage = "Enter a valid 6-digit PIN code")]
        [Display(Name = "PIN Code")]
        public string PinCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Select shop location")]
        [Range(-90.0, 90.0,
            ErrorMessage = "Invalid latitude")]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "Select shop location")]
        [Range(-180.0, 180.0,
            ErrorMessage = "Invalid longitude")]
        public double? Longitude { get; set; }

        [Required(ErrorMessage = "Select specialization")]
        [StringLength(250)]
        public string Specialization { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}