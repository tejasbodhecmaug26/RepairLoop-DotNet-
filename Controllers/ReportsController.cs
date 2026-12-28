using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairLoop.Helpers;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly IReportService _service;

        public ReportsController(IReportService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            DateOnly? fromDate,
            DateOnly? toDate)
        {
            var today =
                DateOnly.FromDateTime(AppointmentRules.NowIndia);

            var model = new AdminReportViewModel
            {
                FromDate = fromDate ?? today.AddDays(-29),

                ToDate = toDate ?? today
            };

            if (!ModelState.IsValid)
            {
                model.ErrorMessage =
                    "Enter valid report dates.";

                return View(model);
            }

            if (model.FromDate > model.ToDate ||
                model.ToDate > today ||
                model.ToDate.DayNumber -
                    model.FromDate.DayNumber > 365)
            {
                model.ErrorMessage =
                    "Select a valid date range of up to 366 days.";

                return View(model);
            }

            var report = await _service.GetReportAsync(
                model.FromDate,
                model.ToDate);

            return View(report);
        }
    }
}