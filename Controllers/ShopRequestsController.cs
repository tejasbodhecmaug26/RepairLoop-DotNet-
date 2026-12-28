using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairLoop.Services.Interfaces;
using System.Security.Claims;

namespace RepairLoop.Controllers
{
    [Authorize(Roles = "ShopOwner")]
    public class ShopRequestsController : Controller
    {
        private readonly IShopRequestService _service;

        public ShopRequestsController(
            IShopRequestService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            int radiusKm = 10)
        {
            int[] allowedRadius = { 5, 10, 20, 50 };

            if (!allowedRadius.Contains(radiusKm))
                return BadRequest("Invalid search radius.");

            if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out int ownerId))
            {
                return Challenge();
            }

            var model = await _service
                .GetNearbyRequestsAsync(ownerId, radiusKm);

            return View(model);
        }
    }
}