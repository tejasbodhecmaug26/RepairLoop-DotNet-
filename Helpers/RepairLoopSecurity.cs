using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Models;

namespace RepairLoop.Helpers
{
    public static class RepairLoopSecurity
    {
        public static IServiceCollection AddRepairLoopSecurity(
            this IServiceCollection services)
        {
            services.AddControllersWithViews(options =>
            {
                options.Filters.Add(
                    new AutoValidateAntiforgeryTokenAttribute());

                options.Conventions.Add(
                    new AdminAreaConvention());
            });

            services.AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";

                    options.AccessDeniedPath =
                        "/Auth/AccessDenied";

                    options.Cookie.Name = "RepairLoop.Auth";

                    options.Cookie.HttpOnly = true;

                    options.Cookie.SecurePolicy =
                        CookieSecurePolicy.Always;

                    options.Cookie.SameSite =
                        SameSiteMode.Lax;

                    options.ExpireTimeSpan =
                        TimeSpan.FromMinutes(30);

                    options.SlidingExpiration = true;

                    options.Events.OnValidatePrincipal =
                        CheckCurrentUserAsync;
                });

            services.AddAuthorization();

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode =
                    StatusCodes.Status429TooManyRequests;

                options.OnRejected =
                    async (context, cancellationToken) =>
                    {
                        var response =
                            context.HttpContext.Response;

                        response.Headers["Retry-After"] = "60";

                        await response.WriteAsync(
                            "Too many sign-in submissions. " +
                            "Please wait one minute and try again.",
                            cancellationToken);
                    };

                options.GlobalLimiter =
                    PartitionedRateLimiter.Create<HttpContext, string>(
                        http =>
                        {
                            var action = http.GetEndpoint()
                                ?.Metadata
                                .GetMetadata<ControllerActionDescriptor>();

                            if (!HttpMethods.IsPost(http.Request.Method)
                                || action == null
                                || !string.Equals(
                                    action.ControllerName,
                                    "Auth",
                                    StringComparison.OrdinalIgnoreCase)
                                || !string.Equals(
                                    action.ActionName,
                                    "Login",
                                    StringComparison.OrdinalIgnoreCase))
                            {
                                return RateLimitPartition
                                    .GetNoLimiter("unlimited");
                            }

                            string ip =
                                http.Connection.RemoteIpAddress
                                    ?.ToString() ?? "unknown";

                            return RateLimitPartition
                                .GetFixedWindowLimiter(
                                    "login:" + ip,
                                    _ => new FixedWindowRateLimiterOptions
                                    {
                                        PermitLimit = 10,

                                        Window =
                                            TimeSpan.FromMinutes(1),

                                        QueueLimit = 0,

                                        AutoReplenishment = true
                                    });
                        });
            });

            return services;
        }

        private static async Task CheckCurrentUserAsync(
            CookieValidatePrincipalContext context)
        {
            var principal = context.Principal;

            if (principal != null &&
                int.TryParse(
                    principal.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                    out int userId))
            {
                var rolesInCookie = principal
                    .FindAll(ClaimTypes.Role)
                    .Select(claim => claim.Value)
                    .ToHashSet(StringComparer.Ordinal);

                var db = context.HttpContext
                    .RequestServices
                    .GetRequiredService<ApplicationDbContext>();

                var currentRoles = await (
                    from account in db.Users.AsNoTracking()

                    join membership in db.UserRoles
                        on account.UserId equals membership.UserId

                    join role in db.Roles
                        on membership.RoleId equals role.RoleId

                    where account.UserId == userId
                        && account.IsActive

                    select role.RoleName

                ).ToListAsync(
                    context.HttpContext.RequestAborted);

                if (rolesInCookie.Count > 0 &&
                    rolesInCookie.IsSubsetOf(currentRoles))
                {
                    return;
                }
            }

            context.RejectPrincipal();

            await context.HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
        }

        private sealed class AdminAreaConvention
            : IApplicationModelConvention
        {
            public void Apply(ApplicationModel application)
            {
                var adminPolicy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .RequireRole("Admin")
                    .Build();

                foreach (var controller in application.Controllers)
                {
                    if (controller.ControllerName
                        is "Admin" or "Reports")
                    {
                        controller.Filters.Add(
                            new AuthorizeFilter(adminPolicy));
                    }
                }
            }
        }
    }
}