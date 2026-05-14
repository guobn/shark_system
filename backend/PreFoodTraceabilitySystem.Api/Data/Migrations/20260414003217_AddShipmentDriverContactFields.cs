using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PreFoodTraceabilitySystem.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddShipmentDriverContactFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "ShipmentRecords",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverName",
                table: "ShipmentRecords",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "ProductShipmentRecords",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverName",
                table: "ProductShipmentRecords",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactPhone",
                table: "ConsumerShipmentRecords",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverName",
                table: "ConsumerShipmentRecords",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "ShipmentRecords");

            migrationBuilder.DropColumn(
                name: "DriverName",
                table: "ShipmentRecords");

            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "ProductShipmentRecords");

            migrationBuilder.DropColumn(
                name: "DriverName",
                table: "ProductShipmentRecords");

            migrationBuilder.DropColumn(
                name: "ContactPhone",
                table: "ConsumerShipmentRecords");

            migrationBuilder.DropColumn(
                name: "DriverName",
                table: "ConsumerShipmentRecords");
        }
    }
}
