using Microsoft.EntityFrameworkCore;
using RepairLoop.Models;

namespace RepairLoop.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database Tables

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<RepairShop> RepairShops { get; set; }
        public DbSet<RepairRequest> RepairRequests { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<RepairHistory> RepairHistory { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Users

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.MobileNumber)
                .HasMaxLength(10);

            // 2. Roles

            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            // 3. UserRoles

            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.User)
                .WithMany()
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<UserRole>()
                .HasOne(ur => ur.Role)
                .WithMany()
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. RepairShops

            modelBuilder.Entity<RepairShop>()
                .HasOne(s => s.Owner)
                .WithMany()
                .HasForeignKey(s => s.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RepairShop>()
                .ToTable("RepairShops", t =>
                {
                    t.HasCheckConstraint(
                        "CK_Shop_Latitude",
                        "[Latitude] BETWEEN -90 AND 90");

                    t.HasCheckConstraint(
                        "CK_Shop_Longitude",
                        "[Longitude] BETWEEN -180 AND 180");

                    t.HasCheckConstraint(
                        "CK_Shop_VerificationStatus",
                        "[VerificationStatus] IN ('Pending', 'Approved', 'Rejected')");
                });

            // 5. RepairRequests

            modelBuilder.Entity<RepairRequest>()
                .HasOne(r => r.Customer)
                .WithMany()
                .HasForeignKey(r => r.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RepairRequest>()
                .ToTable("RepairRequests", t =>
                {
                    t.HasCheckConstraint(
                        "CK_Request_Latitude",
                        "[Latitude] BETWEEN -90 AND 90");

                    t.HasCheckConstraint(
                        "CK_Request_Longitude",
                        "[Longitude] BETWEEN -180 AND 180");

                    t.HasCheckConstraint(
                        "CK_Request_Status",
                        "[Status] IN ('Open', 'Booked', 'Completed', 'Cancelled')");
                });

            // 6. Quotations

            modelBuilder.Entity<Quotation>()
                .HasOne(q => q.RepairRequest)
                .WithMany()
                .HasForeignKey(q => q.RequestId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Quotation>()
                .HasOne(q => q.RepairShop)
                .WithMany()
                .HasForeignKey(q => q.ShopId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Quotation>()
                .Property(q => q.Price)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Quotation>()
                .ToTable("Quotations", t =>
                {
                    t.HasCheckConstraint(
                        "CK_Quotation_Price",
                        "[Price] BETWEEN 0.01 AND 99999999.99");

                    t.HasCheckConstraint(
                        "CK_Quotation_EstimatedDays",
                        "[EstimatedDays] BETWEEN 1 AND 365");

                    t.HasCheckConstraint(
                        "CK_Quotation_WarrantyDays",
                        "[WarrantyDays] BETWEEN 0 AND 730");

                    t.HasCheckConstraint(
                        "CK_Quotation_Status",
                        "[Status] IN ('Pending', 'Accepted', 'Rejected')");
                });

            // 7. Appointments

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Quotation)
                .WithMany()
                .HasForeignKey(a => a.QuotationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .ToTable("Appointments", t =>
                {
                    t.HasCheckConstraint(
                        "CK_Appointment_BookingStatus",
                        "[BookingStatus] IN ('Pending', 'Accepted', 'Rejected', 'Cancelled', 'Completed')");

                    t.HasCheckConstraint(
                        "CK_Appointment_RepairStatus",
                        "[RepairStatus] IN ('NotStarted', 'InProgress', 'Completed')");
                });

            // 8. RepairHistory

            modelBuilder.Entity<RepairHistory>()
                .HasOne(h => h.Appointment)
                .WithMany()
                .HasForeignKey(h => h.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RepairHistory>()
                .HasIndex(h => h.AppointmentId)
                .IsUnique();

            modelBuilder.Entity<RepairHistory>()
                .Property(h => h.FinalCost)
                .HasPrecision(10, 2);

            modelBuilder.Entity<RepairHistory>()
                .ToTable("RepairHistory", t =>
                {
                    t.HasCheckConstraint(
                        "CK_History_FinalCost",
                        "[FinalCost] BETWEEN 0 AND 99999999.99");
                });

            // Default Roles

            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    RoleId = 1,
                    RoleName = "Customer"
                },
                new Role
                {
                    RoleId = 2,
                    RoleName = "ShopOwner"
                },
                new Role
                {
                    RoleId = 3,
                    RoleName = "Admin"
                }
            );

            // Session 30: Database Integrity

            RepairLoopIntegrity.Configure(modelBuilder);
        }
    }
}