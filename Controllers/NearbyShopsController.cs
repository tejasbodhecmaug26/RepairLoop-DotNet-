using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Controllers
{
    [Authorize(Roles = "Customer")]
    public class NearbyShopsController : Controller
    {
        private readonly INearbyShopService _service;

        public NearbyShopsController(
            INearbyShopService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new NearbyShopSearchViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            NearbyShopSearchViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Results = await _service.FindNearbyAsync(
                model.Latitude!.Value,
                model.Longitude!.Value,
                model.RadiusKm);

            model.HasSearched = true;

            return View(model);
        }
    }
}