using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace RepairLoop.ViewModels
{
    public class QuotationCreateViewModel : IValidatableObject
    {
        [Range(1, int.MaxValue)]
        public int RequestId { get; set; }

        [BindNever]
        public int ShopId { get; set; }

        [BindNever]
        public string DeviceName { get; set; } = "";

        [BindNever]
        public string IssueType { get; set; } = "";

        [Required]
        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Enter a valid repair price.")]
        public decimal Price { get; set; }

        [Range(1, 365,
            ErrorMessage = "Estimated days must be between 1 and 365.")]
        [Display(Name = "Estimated Days")]
        public int EstimatedDays { get; set; } = 1;

        [Range(0, 730,
            ErrorMessage = "Warranty days must be between 0 and 730.")]
        [Display(Name = "Warranty Days")]
        public int WarrantyDays { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (decimal.Round(Price, 2) != Price)
            {
                yield return new ValidationResult(
                    "Price can contain only two decimal places.",
                    new[] { nameof(Price) });
            }
        }
    }

    public class QuotationItemViewModel
    {
        public int QuotationId { get; set; }

        public int RequestId { get; set; }

        public string ShopName { get; set; } = "";

        public string DeviceName { get; set; } = "";

        public decimal Price { get; set; }

        public int EstimatedDays { get; set; }

        public int WarrantyDays { get; set; }

        public string? Remarks { get; set; }

        public string Status { get; set; } = "";

        public bool ShopAvailable { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    public class CustomerQuotationsViewModel
    {
        public int RequestId { get; set; }

        public string DeviceName { get; set; } = "";

        public string RequestStatus { get; set; } = "";

        public List<QuotationItemViewModel> Quotations { get; set; }
            = new List<QuotationItemViewModel>();
    }
}