using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;
using System.Security.Claims;

namespace RepairLoop.Controllers
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _service;

        public AppointmentsController(
            IAppointmentService service)
        {
            _service = service;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        [Authorize(Roles = "Customer")]
        [HttpGet]
        public async Task<IActionResult> Book(int quotationId)
        {
            var model = await _service.GetBookingModelAsync(
                CurrentUserId, quotationId);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(
            AppointmentBookingViewModel model)
        {
            var target = await _service.GetBookingModelAsync(
                CurrentUserId, model.QuotationId);

            if (target == null)
                return NotFound();

            model.ShopName = target.ShopName;
            model.DeviceName = target.DeviceName;
            model.Price = target.Price;

            if (!ModelState.IsValid)
                return View(model);

            bool booked = await _service.BookAsync(
                CurrentUserId, model);

            if (!booked)
            {
                ModelState.AddModelError("",
                    "Booking unavailable. Select another time or refresh.");

                return View(model);
            }

            TempData["Success"] =
                "Appointment booked. Waiting for shop confirmation.";

            return RedirectToAction(nameof(MyAppointments));
        }

        [Authorize(Roles = "Customer")]
        [HttpGet]
        public async Task<IActionResult> MyAppointments()
        {
            var appointments = await _service
                .GetCustomerAppointmentsAsync(CurrentUserId);

            return View("Index", new AppointmentListViewModel
            {
                IsShopOwner = false,
                Appointments = appointments
            });
        }

        [Authorize(Roles = "ShopOwner")]
        [HttpGet]
        public async Task<IActionResult> ShopAppointments()
        {
            var appointments = await _service
                .GetShopAppointmentsAsync(CurrentUserId);

            return View("Index", new AppointmentListViewModel
            {
                IsShopOwner = true,
                Appointments = appointments
            });
        }

        [Authorize(Roles = "ShopOwner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            bool result = await _service.AcceptAsync(
                CurrentUserId, id);

            if (result)
                TempData["Success"] = "Appointment accepted.";
            else
                TempData["Error"] = "Appointment cannot be accepted.";

            return RedirectToAction(nameof(ShopAppointments));
        }

        [Authorize(Roles = "ShopOwner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            bool result = await _service.RejectAsync(
                CurrentUserId, id);

            if (result)
                TempData["Success"] = "Appointment rejected.";
            else
                TempData["Error"] = "Appointment cannot be rejected.";

            return RedirectToAction(nameof(ShopAppointments));
        }

        [Authorize(Roles = "Customer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            bool result = await _service.CancelAsync(
                CurrentUserId, id);

            if (result)
                TempData["Success"] = "Appointment cancelled.";
            else
                TempData["Error"] = "Appointment cannot be cancelled.";

            return RedirectToAction(nameof(MyAppointments));
        }
    }
}