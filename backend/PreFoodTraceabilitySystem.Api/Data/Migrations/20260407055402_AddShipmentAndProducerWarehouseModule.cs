using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PreFoodTraceabilitySystem.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddShipmentAndProducerWarehouseModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProducerRawMaterialStocks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProducerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProducerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceRawMaterialBatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Variety = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OriginPlace = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Specification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PesticideTestReport = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StorageCondition = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ShelfLife = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProducerRawMaterialStocks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PurchaseOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LogisticsNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VehicleInfo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FactoryInspectionReport = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SupplierAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProducerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    RawMaterialBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ShippedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentRecords", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProducerRawMaterialStocks_ProducerUserId_ReceivedAt",
                table: "ProducerRawMaterialStocks",
                columns: new[] { "ProducerUserId", "ReceivedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProducerRawMaterialStocks_PurchaseOrderId",
                table: "ProducerRawMaterialStocks",
                column: "PurchaseOrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentRecords_LogisticsNumber",
                table: "ShipmentRecords",
                column: "LogisticsNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentRecords_PurchaseOrderId_Status",
                table: "ShipmentRecords",
                columns: new[] { "PurchaseOrderId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProducerRawMaterialStocks");

            migrationBuilder.DropTable(
                name: "ShipmentRecords");
        }
    }
}
