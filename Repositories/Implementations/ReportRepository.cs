using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RepairLoop.Data;
using RepairLoop.Models;
using RepairLoop.Repositories.Interfaces;
using RepairLoop.ViewModels;
using System.Data;

namespace RepairLoop.Repositories.Implementations
{
    public class ReportRepository : IReportRepository
    {
        private readonly string _connectionString;

        private readonly ApplicationDbContext _context;

        public ReportRepository(
            IConfiguration configuration,
            ApplicationDbContext context)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string is missing.");

            _context = context;
        }

        private string GetTableName<TEntity>()
            where TEntity : class
        {
            var entity = _context.Model
                .FindEntityType(typeof(TEntity))
                ?? throw new InvalidOperationException(
                    "Entity mapping not found.");

            string table = entity.GetTableName()
                ?? throw new InvalidOperationException(
                    "Table mapping not found.");

            string schema = entity.GetSchema()
                ?? _context.Model.GetDefaultSchema()
                ?? "dbo";

            return $"{QuoteIdentifier(schema)}.{QuoteIdentifier(table)}";
        }

        private static string QuoteIdentifier(string name)
        {
            return "[" + name.Replace("]", "]]") + "]";
        }

        public async Task<AdminReportViewModel> GetReportAsync(
            DateTime fromUtc,
            DateTime toUtc)
        {
            var report = new AdminReportViewModel();

            string requests = GetTableName<RepairRequest>();

            string quotations = GetTableName<Quotation>();

            string appointments = GetTableName<Appointment>();

            string history = GetTableName<RepairHistory>();

            string shops = GetTableName<RepairShop>();

            string sql = $@"

                SELECT

                (
                    SELECT COUNT(*)
                    FROM {requests}
                    WHERE CreatedAt >= @FromUtc
                    AND CreatedAt < @ToUtc
                ) AS TotalRequests,

                (
                    SELECT COUNT(*)
                    FROM {quotations}
                    WHERE CreatedAt >= @FromUtc
                    AND CreatedAt < @ToUtc
                ) AS TotalQuotations,

                (
                    SELECT COUNT(*)
                    FROM {appointments}
                    WHERE CreatedAt >= @FromUtc
                    AND CreatedAt < @ToUtc
                ) AS TotalAppointments,

                (
                    SELECT COUNT(*)
                    FROM {history}
                    WHERE CompletedAt >= @FromUtc
                    AND CompletedAt < @ToUtc
                ) AS CompletedRepairs,

                (
                    SELECT COALESCE(SUM(FinalCost), 0)
                    FROM {history}
                    WHERE CompletedAt >= @FromUtc
                    AND CompletedAt < @ToUtc
                ) AS TotalRepairValue;


                SELECT
                    s.ShopId,
                    s.ShopName,
                    COUNT(*) AS CompletedRepairs,
                    SUM(h.FinalCost) AS TotalRepairValue

                FROM {history} h

                INNER JOIN {appointments} a
                    ON h.AppointmentId = a.AppointmentId

                INNER JOIN {quotations} q
                    ON a.QuotationId = q.QuotationId

                INNER JOIN {shops} s
                    ON q.ShopId = s.ShopId

                WHERE h.CompletedAt >= @FromUtc
                AND h.CompletedAt < @ToUtc

                GROUP BY
                    s.ShopId,
                    s.ShopName

                ORDER BY
                    CompletedRepairs DESC,
                    TotalRepairValue DESC,
                    s.ShopName;
            ";

            await using var connection =
                new SqlConnection(_connectionString);

            await using var command =
                new SqlCommand(sql, connection);

            command.Parameters.Add(
                "@FromUtc", SqlDbType.DateTime2).Value = fromUtc;

            command.Parameters.Add(
                "@ToUtc", SqlDbType.DateTime2).Value = toUtc;

            await connection.OpenAsync();

            await using var reader =
                await command.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                report.TotalRequests = reader.GetInt32(0);

                report.TotalQuotations = reader.GetInt32(1);

                report.TotalAppointments = reader.GetInt32(2);

                report.CompletedRepairs = reader.GetInt32(3);

                report.TotalRepairValue = reader.GetDecimal(4);
            }

            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    report.ShopReports.Add(
                        new ShopReportItemViewModel
                        {
                            ShopId = reader.GetInt32(0),

                            ShopName = reader.GetString(1),

                            CompletedRepairs = reader.GetInt32(2),

                            TotalRepairValue = reader.GetDecimal(3)
                        });
                }
            }

            report.HasResults = true;

            return report;
        }
    }
}