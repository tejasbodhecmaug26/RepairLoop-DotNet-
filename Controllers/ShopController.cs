using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Controllers
{
    [Authorize(Roles = "ShopOwner")]
    public class ShopController : Controller
    {
        private readonly IShopService _shopService;

        public ShopController(IShopService shopService)
        {
            _shopService = shopService;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int ownerId))
            {
                return Forbid();
            }

            var dashboard = await _shopService.GetDashboardAsync(
                ownerId,
                User.Identity?.Name ?? "Shop Owner");

            return View(dashboard);
        }

        [HttpGet]
        public async Task<IActionResult> RegisterShop()
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int ownerId))
            {
                return Forbid();
            }

            var dashboard = await _shopService.GetDashboardAsync(
                ownerId,
                User.Identity?.Name ?? "Shop Owner");

            if (dashboard.HasShop)
            {
                return RedirectToAction(nameof(Dashboard));
            }

            return View(new RepairShopViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterShop(
            RepairShopViewModel model)
        {
            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int ownerId))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _shopService
                .RegisterShopAsync(ownerId, model);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);

                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(nameof(Dashboard));
        }
    }
}