using System.ComponentModel.DataAnnotations;

namespace RepairLoop.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }

        public int QuotationId { get; set; }

        [Required]
        public DateOnly AppointmentDate { get; set; }

        [Required]
        public TimeOnly AppointmentTime { get; set; }

        [Required]
        [StringLength(20)]
        public string BookingStatus { get; set; } = "Pending";

        [Required]
        [StringLength(30)]
        public string RepairStatus { get; set; } = "NotStarted";

        [StringLength(250)]
        public string? CancellationReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Quotation Quotation { get; set; } = null!;
    }
}