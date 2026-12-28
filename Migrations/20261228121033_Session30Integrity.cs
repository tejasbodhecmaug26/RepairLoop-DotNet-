using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepairLoop.Migrations
{
    /// <inheritdoc />
    public partial class Session30Integrity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RepairShops_OwnerId",
                table: "RepairShops");

            migrationBuilder.DropIndex(
                name: "IX_Quotations_RequestId",
                table: "Quotations");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_QuotationId",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_RepairShops_OwnerId",
                table: "RepairShops",
                column: "OwnerId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quotations_RequestId_ShopId",
                table: "Quotations",
                columns: new[] { "RequestId", "ShopId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_QuotationId",
                table: "Appointments",
                column: "QuotationId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RepairShops_OwnerId",
                table: "RepairShops");

            migrationBuilder.DropIndex(
                name: "IX_Quotations_RequestId_ShopId",
                table: "Quotations");

            migrationBuilder.DropIndex(
                name: "IX_Appointments_QuotationId",
                table: "Appointments");

            migrationBuilder.CreateIndex(
                name: "IX_RepairShops_OwnerId",
                table: "RepairShops",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_Quotations_RequestId",
                table: "Quotations",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_QuotationId",
                table: "Appointments",
                column: "QuotationId");
        }
    }
}
