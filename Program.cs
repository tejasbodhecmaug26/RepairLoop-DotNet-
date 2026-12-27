using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using RepairLoop.Data;
using RepairLoop.Helpers;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.Repositories.Implementations;
using RepairLoop.Services.Interfaces;
using RepairLoop.Services.Implementations;

namespace RepairLoop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<ApplicationDbContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString(
                        "DefaultConnection")));

            // Authentication
            builder.Services.AddScoped<IAuthRepository, AuthRepository>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<PasswordHelper>();

            // Admin
            builder.Services.AddScoped<IAdminRepository, AdminRepository>();
            builder.Services.AddScoped<IAdminService, AdminService>();

            // Shop Owner
            builder.Services.AddScoped<IShopRepository, ShopRepository>();
            builder.Services.AddScoped<IShopService, ShopService>();

            builder.Services.AddAuthentication(
                CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Auth/Login";
                    options.AccessDeniedPath = "/Auth/AccessDenied";

                    options.Cookie.Name = "RepairLoop.Auth";
                    options.Cookie.HttpOnly = true;

                    options.Cookie.SecurePolicy =
                        CookieSecurePolicy.Always;

                    options.Cookie.SameSite = SameSiteMode.Lax;

                    options.ExpireTimeSpan =
                        TimeSpan.FromMinutes(30);

                    options.SlidingExpiration = true;

                    options.Events.OnValidatePrincipal =
                        async context =>
                        {
                            var userIdValue = context.Principal?
                                .FindFirst(ClaimTypes.NameIdentifier)?
                                .Value;

                            if (!int.TryParse(
                                userIdValue, out int userId))
                            {
                                context.RejectPrincipal();

                                await context.HttpContext.SignOutAsync(
                                    CookieAuthenticationDefaults
                                        .AuthenticationScheme);

                                return;
                            }

                            var dbContext = context.HttpContext
                                .RequestServices
                                .GetRequiredService<ApplicationDbContext>();

                            bool isActive = await dbContext.Users
                                .AsNoTracking()
                                .AnyAsync(u =>
                                    u.UserId == userId &&
                                    u.IsActive);

                            if (!isActive)
                            {
                                context.RejectPrincipal();

                                await context.HttpContext.SignOutAsync(
                                    CookieAuthenticationDefaults
                                        .AuthenticationScheme);
                            }
                        };
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}