using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Helpers;
using RepairLoop.Repositories.Implementations;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.Services.Implementations;
using RepairLoop.Services.Interfaces;

namespace RepairLoop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // MVC, Authentication and Security

            builder.Services.AddRepairLoopSecurity();

            // Database Connection

            builder.Services.AddDbContext<ApplicationDbContext>(
                options =>
                    options.UseSqlServer(
                        builder.Configuration.GetConnectionString(
                            "DefaultConnection")));

            // Authentication

            builder.Services.AddScoped<IAuthRepository, AuthRepository>();

            builder.Services.AddScoped<IAuthService, AuthService>();

            builder.Services.AddScoped<PasswordHelper>();

            // Admin

            builder.Services.AddScoped<IAdminRepository, AdminRepository>();

            builder.Services.AddScoped<IAdminService, AdminService>();

            // Repair Shop

            builder.Services.AddScoped<IShopRepository, ShopRepository>();

            builder.Services.AddScoped<IShopService, ShopService>();

            // Customer

            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

            builder.Services.AddScoped<ICustomerService, CustomerService>();

            // Nearby Repair Shops

            builder.Services.AddScoped<INearbyShopRepository, NearbyShopRepository>();

            builder.Services.AddScoped<INearbyShopService, NearbyShopService>();

            // Nearby Repair Requests

            builder.Services.AddScoped<IShopRequestRepository, ShopRequestRepository>();

            builder.Services.AddScoped<IShopRequestService, ShopRequestService>();

            // Quotations

            builder.Services.AddScoped<IQuotationRepository, QuotationRepository>();

            builder.Services.AddScoped<IQuotationService, QuotationService>();

            // Appointments

            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();

            builder.Services.AddScoped<IAppointmentService, AppointmentService>();

            // Repair Tracking and History

            builder.Services.AddScoped<IRepairTrackingRepository, RepairTrackingRepository>();

            builder.Services.AddScoped<IRepairTrackingService, RepairTrackingService>();

            // Admin Reports

            builder.Services.AddScoped<IReportRepository, ReportRepository>();

            builder.Services.AddScoped<IReportService, ReportService>();

            var app = builder.Build();

            // Middleware

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");

                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseRateLimiter();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();

            // Default Routing

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}