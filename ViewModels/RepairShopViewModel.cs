using System.ComponentModel.DataAnnotations;
using RepairLoop.Helpers;

namespace RepairLoop.ViewModels
{
    public class RepairShopViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Shop name is required.")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Shop Name")]
        public string ShopName { get; set; } = "";

        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^[6-9][0-9]{9}$",
            ErrorMessage = "Enter a valid 10-digit mobile number.")]
        [Display(Name = "Shop Mobile Number")]
        public string MobileNumber { get; set; } = "";

        [Required(ErrorMessage = "Shop address is required.")]
        [StringLength(250, MinimumLength = 10)]
        public string Address { get; set; } = "";

        [Required(ErrorMessage = "Please select a city.")]
        [StringLength(50)]
        public string City { get; set; } = "";

        [Required(ErrorMessage = "Please select a state.")]
        [StringLength(50)]
        public string State { get; set; } = "";

        [Required(ErrorMessage = "PIN code is required.")]
        [RegularExpression(@"^[1-9][0-9]{5}$",
            ErrorMessage = "Enter a valid 6-digit PIN code.")]
        [Display(Name = "PIN Code")]
        public string PinCode { get; set; } = "";

        [Required(ErrorMessage = "Select shop location.")]
        [Range(-90.0, 90.0,
            ErrorMessage = "Invalid latitude.")]
        public double? Latitude { get; set; }

        [Required(ErrorMessage = "Select shop location.")]
        [Range(-180.0, 180.0,
            ErrorMessage = "Invalid longitude.")]
        public double? Longitude { get; set; }

        [Required(ErrorMessage = "Select specialization.")]
        [StringLength(250)]
        public string Specialization { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (!DropdownOptions.States.Contains(State))
            {
                yield return new ValidationResult(
                    "Please select a valid state.",
                    new[] { nameof(State) });
            }

            if (!DropdownOptions.Cities.Contains(City))
            {
                yield return new ValidationResult(
                    "Please select a valid city.",
                    new[] { nameof(City) });
            }

            if (!DropdownOptions.Specializations
                .Contains(Specialization))
            {
                yield return new ValidationResult(
                    "Please select a valid specialization.",
                    new[] { nameof(Specialization) });
            }
        }
    }
}