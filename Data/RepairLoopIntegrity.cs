using Microsoft.EntityFrameworkCore;
using RepairLoop.Models;

namespace RepairLoop.Data
{
    public static class RepairLoopIntegrity
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RepairShop>()
                .HasIndex(s => s.OwnerId)
                .IsUnique();

            modelBuilder.Entity<Quotation>()
                .HasIndex(q => new { q.RequestId, q.ShopId })
                .IsUnique();

            modelBuilder.Entity<Appointment>()
                .HasIndex(a => a.QuotationId)
                .IsUnique();

            modelBuilder.Entity<RepairHistory>()
                .HasIndex(h => h.AppointmentId)
                .IsUnique();
        }
    }
}