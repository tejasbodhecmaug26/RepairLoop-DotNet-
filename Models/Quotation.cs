using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace RepairLoop.Models
{
    public class Quotation
    {
        [Key]
        public int QuotationId { get; set; }

        public int RequestId { get; set; }

        public int ShopId { get; set; }

        [Precision(10, 2)]
        [Range(typeof(decimal), "0.01", "99999999.99")]
        public decimal Price { get; set; }

        [Range(1, 365)]
        public int EstimatedDays { get; set; }

        [Range(0, 730)]
        public int WarrantyDays { get; set; }

        [StringLength(500)]
        public string Remarks { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public RepairRequest RepairRequest { get; set; } = null!;

        public RepairShop RepairShop { get; set; } = null!;
    }
}