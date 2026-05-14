using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PreFoodTraceabilitySystem.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddConsumerShipmentModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConsumerShipmentRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumerOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LogisticsNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VehicleInfo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FactoryInspectionReport = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SellerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConsumerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductionBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ShippedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerShipmentRecords", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerOrders_SellerUserId_Status_CreatedAt",
                table: "ConsumerOrders",
                columns: new[] { "SellerUserId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerShipmentRecords_ConsumerOrderId_Status",
                table: "ConsumerShipmentRecords",
                columns: new[] { "ConsumerOrderId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerShipmentRecords_LogisticsNumber",
                table: "ConsumerShipmentRecords",
                column: "LogisticsNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConsumerShipmentRecords");

            migrationBuilder.DropIndex(
                name: "IX_ConsumerOrders_SellerUserId_Status_CreatedAt",
                table: "ConsumerOrders");
        }
    }
}
