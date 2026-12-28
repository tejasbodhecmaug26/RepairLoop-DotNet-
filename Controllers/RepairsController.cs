using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;
using System.Security.Claims;

namespace RepairLoop.Controllers
{
    [Authorize]
    public class RepairsController : Controller
    {
        private readonly IRepairTrackingService _service;

        public RepairsController(
            IRepairTrackingService service)
        {
            _service = service;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        [Authorize(Roles = "ShopOwner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Start(int id)
        {
            bool result = await _service.StartAsync(
                CurrentUserId, id);

            if (result)
                TempData["Success"] = "Repair started successfully.";
            else
                TempData["Error"] = "Repair cannot be started.";

            return RedirectToAction(
                "ShopAppointments", "Appointments");
        }

        [Authorize(Roles = "ShopOwner")]
        [HttpGet]
        public async Task<IActionResult> Complete(int id)
        {
            var model = await _service
                .GetCompletionModelAsync(CurrentUserId, id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        [Authorize(Roles = "ShopOwner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(
            RepairCompletionViewModel model)
        {
            var target = await _service.GetCompletionModelAsync(
                CurrentUserId, model.AppointmentId);

            if (target == null)
                return NotFound();

            model.DeviceName = target.DeviceName;
            model.ShopName = target.ShopName;
            model.AgreedPrice = target.AgreedPrice;
            model.WarrantyDays = target.WarrantyDays;

            if (model.FinalCost > target.AgreedPrice)
            {
                ModelState.AddModelError(
                    nameof(model.FinalCost),
                    "Final cost cannot exceed the accepted quotation.");
            }

            if (!ModelState.IsValid)
                return View(model);

            bool completed = await _service.CompleteAsync(
                CurrentUserId, model);

            if (!completed)
            {
                TempData["Error"] = "Repair could not be completed.";

                return RedirectToAction(
                    "ShopAppointments", "Appointments");
            }

            TempData["Success"] =
                "Repair completed and history saved successfully.";

            return RedirectToAction(nameof(ShopHistory));
        }

        [Authorize(Roles = "Customer")]
        [HttpGet]
        public async Task<IActionResult> CustomerHistory()
        {
            var history = await _service
                .GetCustomerHistoryAsync(CurrentUserId);

            return View("History", new RepairHistoryListViewModel
            {
                IsShopOwner = false,
                History = history
            });
        }

        [Authorize(Roles = "ShopOwner")]
        [HttpGet]
        public async Task<IActionResult> ShopHistory()
        {
            var history = await _service
                .GetShopHistoryAsync(CurrentUserId);

            return View("History", new RepairHistoryListViewModel
            {
                IsShopOwner = true,
                History = history
            });
        }
    }
}