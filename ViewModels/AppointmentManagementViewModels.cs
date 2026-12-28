using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using RepairLoop.Helpers;

namespace RepairLoop.ViewModels
{
    public class AppointmentBookingViewModel : IValidatableObject
    {
        [Range(1, int.MaxValue)]
        public int QuotationId { get; set; }

        [BindNever]
        public string ShopName { get; set; } = "";

        [BindNever]
        public string DeviceName { get; set; } = "";

        [BindNever]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Select appointment date.")]
        [Display(Name = "Appointment Date")]
        public DateOnly? AppointmentDate { get; set; }

        [Required(ErrorMessage = "Select appointment time.")]
        [Display(Name = "Appointment Time")]
        public TimeOnly? AppointmentTime { get; set; }

        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (AppointmentDate.HasValue &&
                AppointmentTime.HasValue)
            {
                string? error =
                    AppointmentRules.GetValidationError(
                        AppointmentDate.Value,
                        AppointmentTime.Value);

                if (error != null)
                {
                    yield return new ValidationResult(error);
                }
            }
        }
    }

    public class AppointmentItemViewModel
    {
        public int AppointmentId { get; set; }

        public int RequestId { get; set; }

        public string ShopName { get; set; } = "";

        public string DeviceName { get; set; } = "";

        public decimal Price { get; set; }

        public DateOnly AppointmentDate { get; set; }

        public TimeOnly AppointmentTime { get; set; }

        public string BookingStatus { get; set; } = "";

        public string RepairStatus { get; set; } = "";

        public string? CancellationReason { get; set; }

        public bool ShopAvailable { get; set; }

        public bool CustomerActive { get; set; }

        public bool IsPending =>
            BookingStatus == "Pending";

        public bool CanAccept =>
            IsPending &&
            ShopAvailable &&
            CustomerActive &&
            AppointmentRules.IsFuture(
                AppointmentDate, AppointmentTime);
    }

    public class AppointmentListViewModel
    {
        public bool IsShopOwner { get; set; }

        public List<AppointmentItemViewModel> Appointments
        { get; set; } = new List<AppointmentItemViewModel>();
    }
}