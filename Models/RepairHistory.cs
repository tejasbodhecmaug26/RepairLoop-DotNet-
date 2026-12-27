using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace RepairLoop.Models
{
    public class RepairHistory
    {
        [Key]
        public int HistoryId { get; set; }

        public int AppointmentId { get; set; }

        [Required]
        [StringLength(500)]
        public string RepairDetails { get; set; } = string.Empty;

        [Precision(10, 2)]
        [Range(typeof(decimal), "0", "99999999.99")]
        public decimal FinalCost { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;

        public DateOnly? WarrantyExpiryDate { get; set; }

        public Appointment Appointment { get; set; } = null!;
    }
}