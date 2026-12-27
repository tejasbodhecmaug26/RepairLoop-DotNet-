using System.ComponentModel.DataAnnotations;

namespace RepairLoop.ViewModels
{
    public class QuotationViewModel
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Invalid repair request")]
        public int RequestId { get; set; }

        [Required(ErrorMessage = "Enter repair price")]
        [Range(typeof(decimal), "0.01", "99999999.99",
            ErrorMessage = "Enter a valid positive repair price")]
        public decimal? Price { get; set; }

        [Required(ErrorMessage = "Enter estimated repair days")]
        [Range(1, 365,
            ErrorMessage = "Estimated days must be between 1 and 365")]
        public int? EstimatedDays { get; set; }

        [Required(ErrorMessage = "Enter warranty days")]
        [Range(0, 730,
            ErrorMessage = "Warranty must be between 0 and 730 days")]
        public int? WarrantyDays { get; set; }

        [StringLength(500,
            ErrorMessage = "Remarks cannot exceed 500 characters")]
        public string? Remarks { get; set; }
    }
}