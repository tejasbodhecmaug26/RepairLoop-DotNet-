using System.ComponentModel.DataAnnotations;
using RepairLoop.Helpers;

namespace RepairLoop.ViewModels
{
    public class RepairRequestViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Please select device type.")]
        [StringLength(50)]
        [Display(Name = "Device Type")]
        public string DeviceType { get; set; } = "";

        [Required(ErrorMessage = "Please select brand.")]
        [StringLength(50)]
        public string Brand { get; set; } = "";

        [Required(ErrorMessage = "Device model is required.")]
        [StringLength(100)]
        [Display(Name = "Device Model")]
        public string DeviceModel { get; set; } = "";

        [Required(ErrorMessage = "Please select issue type.")]
        [StringLength(100)]
        [Display(Name = "Issue Type")]
        public string IssueType { get; set; } = "";

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, MinimumLength = 10,
            ErrorMessage =
            "Description must contain 10 to 1000 characters.")]
        public string Description { get; set; } = "";

        [Required(ErrorMessage = "Please select city.")]
        [StringLength(50)]
        public string City { get; set; } = "";

        [Required(ErrorMessage = "PIN code is required.")]
        [RegularExpression(@"^[1-9][0-9]{5}$",
            ErrorMessage = "Enter a valid 6-digit PIN code.")]
        [Display(Name = "PIN Code")]
        public string PinCode { get; set; } = "";

        [Required(ErrorMessage = "Location latitude is required.")]
        [Range(-90.0, 90.0,
            ErrorMessage = "Invalid latitude.")]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "Location longitude is required.")]
        [Range(-180.0, 180.0,
            ErrorMessage = "Invalid longitude.")]
        public double? Longitude { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (!DropdownOptions.DeviceTypes.Contains(DeviceType))
            {
                yield return new ValidationResult(
                    "Please select a valid device type.",
                    new[] { nameof(DeviceType) });
            }

            if (!DropdownOptions.Brands.Contains(Brand))
            {
                yield return new ValidationResult(
                    "Please select a valid brand.",
                    new[] { nameof(Brand) });
            }

            if (!DropdownOptions.IssueTypes.Contains(IssueType))
            {
                yield return new ValidationResult(
                    "Please select a valid issue type.",
                    new[] { nameof(IssueType) });
            }

            if (!DropdownOptions.Cities.Contains(City))
            {
                yield return new ValidationResult(
                    "Please select a valid city.",
                    new[] { nameof(City) });
            }
        }
    }
}