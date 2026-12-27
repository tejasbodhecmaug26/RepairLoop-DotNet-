using System.ComponentModel.DataAnnotations;

namespace RepairLoop.ViewModels
{
    public class AppointmentViewModel : IValidatableObject
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Invalid quotation")]
        public int QuotationId { get; set; }

        [Required(ErrorMessage = "Select appointment date")]
        [DataType(DataType.Date)]
        public DateOnly? AppointmentDate { get; set; }

        [Required(ErrorMessage = "Select appointment time")]
        [DataType(DataType.Time)]
        public TimeOnly? AppointmentTime { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (AppointmentDate.HasValue &&
                AppointmentTime.HasValue)
            {
                var now = DateTimeOffset.UtcNow
                    .ToOffset(TimeSpan.FromHours(5.5));

                var appointment = AppointmentDate.Value
                    .ToDateTime(AppointmentTime.Value);

                if (appointment <= now.DateTime)
                {
                    yield return new ValidationResult(
                        "Appointment must be in the future",
                        new[] { nameof(AppointmentDate),
                                nameof(AppointmentTime) });
                }
            }
        }
    }
}