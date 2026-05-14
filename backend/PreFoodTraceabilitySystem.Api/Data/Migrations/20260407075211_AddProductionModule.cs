using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PreFoodTraceabilitySystem.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProductionModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProducerProductStocks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProducerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProducerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductBatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductionBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProductSpecification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SourceRawMaterialBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProcessFlow = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    QualityInspectionReport = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    InboundTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProducerProductStocks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductBatches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProducerUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProducerAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductionBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProductSpecification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ProductionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ProductionQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SourceStockId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SourceRawMaterialBatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DataHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    TxHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    LastUpdateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OnChainStatus = table.Column<int>(type: "int", nullable: false),
                    OnChainTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductBatches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProductProcessInfos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductBatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProcessFlow = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    EquipmentInfo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ProcessTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OperatorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    QualityInspectionReport = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ActualInboundQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InboundTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductProcessInfos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductProcessInfos_ProductBatches_ProductBatchId",
                        column: x => x.ProductBatchId,
                        principalTable: "ProductBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProducerProductStocks_ProducerUserId_InboundTime",
                table: "ProducerProductStocks",
                columns: new[] { "ProducerUserId", "InboundTime" });

            migrationBuilder.CreateIndex(
                name: "IX_ProducerProductStocks_ProductBatchId",
                table: "ProducerProductStocks",
                column: "ProductBatchId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductBatches_ProducerUserId_Status_CreatedAt",
                table: "ProductBatches",
                columns: new[] { "ProducerUserId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ProductBatches_ProductionBatchNumber",
                table: "ProductBatches",
                column: "ProductionBatchNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductProcessInfos_ProductBatchId",
                table: "ProductProcessInfos",
                column: "ProductBatchId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProducerProductStocks");

            migrationBuilder.DropTable(
                name: "ProductProcessInfos");

            migrationBuilder.DropTable(
                name: "ProductBatches");
        }
    }
}
