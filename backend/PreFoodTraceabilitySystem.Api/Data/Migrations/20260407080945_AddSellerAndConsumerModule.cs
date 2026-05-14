using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PreFoodTraceabilitySystem.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSellerAndConsumerModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ConsumerOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ConsumerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SellerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SellerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SellerProductStockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductionBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumerOrders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductSalesOrders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SellerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SellerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProducerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProducerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProducerName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ProductStockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductionBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrderQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpectedDeliveryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransportRequirement = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSalesOrders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductShipmentRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductSalesOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LogisticsNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VehicleInfo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FactoryInspectionReport = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ProducerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SellerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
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
                    table.PrimaryKey("PK_ProductShipmentRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SellerProductStocks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SellerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SellerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SourceProductBatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductSalesOrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductionBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProductSpecification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SourceRawMaterialBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ReceivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SellerProductStocks", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerOrders_ConsumerUserId_Status_CreatedAt",
                table: "ConsumerOrders",
                columns: new[] { "ConsumerUserId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ConsumerOrders_OrderNumber",
                table: "ConsumerOrders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSalesOrders_OrderNumber",
                table: "ProductSalesOrders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductSalesOrders_ProducerUserId_Status_CreatedAt",
                table: "ProductSalesOrders",
                columns: new[] { "ProducerUserId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductSalesOrders_SellerUserId_Status_CreatedAt",
                table: "ProductSalesOrders",
                columns: new[] { "SellerUserId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductShipmentRecords_LogisticsNumber",
                table: "ProductShipmentRecords",
                column: "LogisticsNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductShipmentRecords_ProductSalesOrderId_Status",
                table: "ProductShipmentRecords",
                columns: new[] { "ProductSalesOrderId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_SellerProductStocks_ProductSalesOrderId",
                table: "SellerProductStocks",
                column: "ProductSalesOrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SellerProductStocks_SellerUserId_ReceivedAt",
                table: "SellerProductStocks",
                columns: new[] { "SellerUserId", "ReceivedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ConsumerOrders");

            migrationBuilder.DropTable(
                name: "ProductSalesOrders");

            migrationBuilder.DropTable(
                name: "ProductShipmentRecords");

            migrationBuilder.DropTable(
                name: "SellerProductStocks");
        }
    }
}
