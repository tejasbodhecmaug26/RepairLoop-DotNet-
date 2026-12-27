using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RepairLoop.Services.Interfaces;
using RepairLoop.ViewModels;

namespace RepairLoop.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // Display Registration Page
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        // Process Registration
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result =
                await _authService.RegisterAsync(model);

            if (!result.Success)
            {
                ModelState.AddModelError("", result.Message);

                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;

            return RedirectToAction(nameof(Login));
        }

        // Display Login Page
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // Process Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result =
                await _authService.LoginAsync(model);

            if (!result.Success || result.User == null)
            {
                ModelState.AddModelError("", result.Message);

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    result.User.UserId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    result.User.Name),

                new Claim(
                    ClaimTypes.Email,
                    result.User.Email)
            };

            foreach (var role in result.Roles)
            {
                claims.Add(
                    new Claim(ClaimTypes.Role, role));
            }

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            var properties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                properties);

            // Role-based redirection
            if (result.Roles.Contains("Admin"))
            {
                return RedirectToAction(
                    "Dashboard", "Admin");
            }

            if (result.Roles.Contains("ShopOwner"))
            {
                return RedirectToAction(
                    "Dashboard", "Shop");
            }

            if (result.Roles.Contains("Customer"))
            {
                return RedirectToAction(
                    "Dashboard", "Customer");
            }

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(AccessDenied));
        }

        // Logout
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Auth");
        }

        // Access Denied
        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            Response.StatusCode = 403;

            return View();
        }
    }
}