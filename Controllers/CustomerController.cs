using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;
using System.Security.Claims;

namespace RepairLoop.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService service)
        {
            _service = service;
        }

        private int CustomerId =>
            int.Parse(User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        public async Task<IActionResult> Dashboard()
        {
            var model = await _service
                .GetDashboardAsync(CustomerId);

            model.CustomerName =
                User.Identity?.Name ?? "Customer";

            return View(model);
        }

        [HttpGet]
        public IActionResult CreateRequest()
        {
            return View(new RepairRequestViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRequest(
            RepairRequestViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _service.CreateRequestAsync(CustomerId, model);

            TempData["Success"] =
                "Repair request created successfully.";

            return RedirectToAction(nameof(MyRequests));
        }

        public async Task<IActionResult> MyRequests()
        {
            var requests = await _service
                .GetRequestsAsync(CustomerId);

            return View(requests);
        }

        public async Task<IActionResult> RequestDetails(int id)
        {
            var request = await _service
                .GetRequestAsync(CustomerId, id);

            if (request == null)
                return NotFound();

            return View(request);
        }

        [HttpGet]
        public async Task<IActionResult> EditRequest(int id)
        {
            var request = await _service
                .GetRequestAsync(CustomerId, id);

            if (request == null)
                return NotFound();

            if (!request.CanEdit)
            {
                TempData["Error"] = "Request cannot be edited.";

                return RedirectToAction(nameof(MyRequests));
            }

            ViewData["RequestId"] = id;

            return View(new RepairRequestViewModel
            {
                DeviceType = request.DeviceType,
                Brand = request.Brand,
                DeviceModel = request.DeviceModel,
                IssueType = request.IssueType,
                Description = request.Description,
                City = request.City,
                PinCode = request.PinCode,
                Latitude = request.Latitude,
                Longitude = request.Longitude
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRequest(
            int id, RepairRequestViewModel model)
        {
            var request = await _service
                .GetRequestAsync(CustomerId, id);

            if (request == null)
                return NotFound();

            if (!request.CanEdit)
            {
                TempData["Error"] = "Request cannot be edited.";

                return RedirectToAction(nameof(MyRequests));
            }

            ViewData["RequestId"] = id;

            if (!ModelState.IsValid)
                return View(model);

            bool updated = await _service
                .UpdateRequestAsync(CustomerId, id, model);

            if (updated)
                TempData["Success"] = "Request updated successfully.";
            else
                TempData["Error"] = "Request could not be updated.";

            return RedirectToAction(nameof(MyRequests));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelRequest(int id)
        {
            bool cancelled = await _service
                .CancelRequestAsync(CustomerId, id);

            if (cancelled)
                TempData["Success"] = "Request cancelled successfully.";
            else
                TempData["Error"] = "Request cannot be cancelled.";

            return RedirectToAction(nameof(MyRequests));
        }
    }
}