using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RepairLoop.Models;

namespace RepairLoop.Data
{
    public static class RepairLoopIntegrity
    {
        /// <summary>
        /// Checks an exception chain for SQL Server deadlock (1205) or unique constraint (2601/2627) conflicts.
        /// </summary>
        public static bool IsConcurrencyOrUniqueConflict(Exception exception)
        {
            for (Exception? current = exception;
                 current != null;
                 current = current.InnerException)
            {
                if (current is SqlException sql &&
                    (sql.Number == 1205 ||
                     sql.Number == 2601 ||
                     sql.Number == 2627))
                {
                    return true;
                }
            }

            return false;
        }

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