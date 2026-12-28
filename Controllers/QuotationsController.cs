using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;
using System.Security.Claims;

namespace RepairLoop.Controllers
{
    [Authorize]
    public class QuotationsController : Controller
    {
        private readonly IQuotationService _service;

        public QuotationsController(IQuotationService service)
        {
            _service = service;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        [Authorize(Roles = "ShopOwner")]
        [HttpGet]
        public async Task<IActionResult> Create(int requestId)
        {
            var model = await _service.GetCreateModelAsync(
                CurrentUserId, requestId);

            if (model == null)
            {
                TempData["Error"] =
                    "This request is unavailable for quotation.";

                return RedirectToAction("Index", "ShopRequests");
            }

            return View(model);
        }

        [Authorize(Roles = "ShopOwner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            QuotationCreateViewModel model)
        {
            var target = await _service.GetCreateModelAsync(
                CurrentUserId, model.RequestId);

            if (target == null)
            {
                TempData["Error"] =
                    "This request is unavailable for quotation.";

                return RedirectToAction("Index", "ShopRequests");
            }

            model.DeviceName = target.DeviceName;
            model.IssueType = target.IssueType;

            if (!ModelState.IsValid)
                return View(model);

            bool submitted = await _service.SubmitAsync(
                CurrentUserId, model);

            if (!submitted)
            {
                TempData["Error"] =
                    "Quotation could not be submitted. Refresh and try again.";

                return RedirectToAction("Index", "ShopRequests");
            }

            TempData["Success"] =
                "Quotation submitted successfully.";

            return RedirectToAction(nameof(MyQuotations));
        }

        [Authorize(Roles = "ShopOwner")]
        [HttpGet]
        public async Task<IActionResult> MyQuotations()
        {
            var quotations = await _service
                .GetShopQuotationsAsync(CurrentUserId);

            return View(quotations);
        }

        [Authorize(Roles = "Customer")]
        [HttpGet]
        public async Task<IActionResult> ForRequest(int requestId)
        {
            var model = await _service
                .GetCustomerQuotationsAsync(
                    CurrentUserId, requestId);

            if (model == null)
                return NotFound();

            return View(model);
        }
    }
}