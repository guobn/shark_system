using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PreFoodTraceabilitySystem.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRawMaterialModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RawMaterialBatches",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierAccount = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BatchNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Variety = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CurrentQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OriginPlace = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HarvestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InboundDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InboundQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OutboundQuantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Specification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PesticideTestReport = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StorageCondition = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ShelfLife = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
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
                    table.PrimaryKey("PK_RawMaterialBatches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RawMaterialExtraInfos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RawMaterialBatchId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PesticideTestReport = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    StorageCondition = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ShelfLife = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RawMaterialExtraInfos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RawMaterialExtraInfos_RawMaterialBatches_RawMaterialBatchId",
                        column: x => x.RawMaterialBatchId,
                        principalTable: "RawMaterialBatches",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialBatches_BatchNumber",
                table: "RawMaterialBatches",
                column: "BatchNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialBatches_SupplierUserId_Status_InboundDate",
                table: "RawMaterialBatches",
                columns: new[] { "SupplierUserId", "Status", "InboundDate" });

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialExtraInfos_RawMaterialBatchId",
                table: "RawMaterialExtraInfos",
                column: "RawMaterialBatchId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RawMaterialExtraInfos");

            migrationBuilder.DropTable(
                name: "RawMaterialBatches");
        }
    }
}
