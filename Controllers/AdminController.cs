using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepairLoop.Enums;
using RepairLoop.Services.Interfaces;

namespace RepairLoop.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        // 1. Admin Dashboard
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var dashboard = await _adminService
                .GetDashboardStatsAsync();

            return View(dashboard);
        }

        // 2. Manage Users
        [HttpGet]
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _adminService
                .GetAllUsersAsync();

            return View(users);
        }

        // 3. Block User
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlockUser(int userId)
        {
            var result = await _adminService
                .UpdateUserStatusAsync(userId, false);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction(nameof(ManageUsers));
        }

        // 4. Activate User
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivateUser(int userId)
        {
            var result = await _adminService
                .UpdateUserStatusAsync(userId, true);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction(nameof(ManageUsers));
        }

        // 5. Manage Repair Shops
        [HttpGet]
        public async Task<IActionResult> ManageShops()
        {
            var shops = await _adminService
                .GetAllShopsAsync();

            return View(shops);
        }

        // 6. Approve Repair Shop
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveShop(int shopId)
        {
            var result = await _adminService
                .UpdateShopStatusAsync(
                    shopId,
                    VerificationStatus.Approved.ToString());

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction(nameof(ManageShops));
        }

        // 7. Reject Repair Shop
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectShop(int shopId)
        {
            var result = await _adminService
                .UpdateShopStatusAsync(
                    shopId,
                    VerificationStatus.Rejected.ToString());

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.Message;
            }
            else
            {
                TempData["ErrorMessage"] = result.Message;
            }

            return RedirectToAction(nameof(ManageShops));
        }
    }
}