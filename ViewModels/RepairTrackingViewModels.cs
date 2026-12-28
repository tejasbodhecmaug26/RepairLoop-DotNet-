using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RepairLoop.Helpers;

namespace RepairLoop.ViewModels
{
    public class RepairCompletionViewModel : IValidatableObject
    {
        [Range(1, int.MaxValue)]
        public int AppointmentId { get; set; }

        [BindNever]
        public string DeviceName { get; set; } = "";

        [BindNever]
        public string ShopName { get; set; } = "";

        [BindNever]
        public decimal AgreedPrice { get; set; }

        [BindNever]
        public int WarrantyDays { get; set; }

        [Required(ErrorMessage = "Repair details are required.")]
        [StringLength(500, MinimumLength = 10)]
        [Display(Name = "Repair Details")]
        public string RepairDetails { get; set; } = "";

        [Range(typeof(decimal), "0.01", "99999999.99")]
        [Display(Name = "Final Repair Cost")]
        public decimal FinalCost { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (decimal.Round(FinalCost, 2) != FinalCost)
            {
                yield return new ValidationResult(
                    "Price can contain only two decimal places.",
                    new[] { nameof(FinalCost) });
            }
        }
    }

    public class RepairHistoryItemViewModel
    {
        public int HistoryId { get; set; }

        public int AppointmentId { get; set; }

        public string DeviceName { get; set; } = "";

        public string ShopName { get; set; } = "";

        public string RepairDetails { get; set; } = "";

        public decimal FinalCost { get; set; }

        public DateTime CompletedAt { get; set; }

        public DateOnly? WarrantyExpiryDate { get; set; }

        public bool IsWarrantyActive =>
            WarrantyExpiryDate.HasValue &&
            WarrantyExpiryDate.Value >=
                DateOnly.FromDateTime(AppointmentRules.NowIndia);
    }

    public class RepairHistoryListViewModel
    {
        public bool IsShopOwner { get; set; }

        public List<RepairHistoryItemViewModel> History { get; set; }
            = new List<RepairHistoryItemViewModel>();
    }
}