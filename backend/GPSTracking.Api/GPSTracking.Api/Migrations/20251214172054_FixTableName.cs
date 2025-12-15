using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GPSTracking.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixTableName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GpsCoordinate_Vehicles_VehicleId",
                table: "GpsCoordinate");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GpsCoordinate",
                table: "GpsCoordinate");

            migrationBuilder.RenameTable(
                name: "GpsCoordinate",
                newName: "GpsCoordinates");

            migrationBuilder.RenameIndex(
                name: "IX_GpsCoordinate_VehicleId",
                table: "GpsCoordinates",
                newName: "IX_GpsCoordinates_VehicleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GpsCoordinates",
                table: "GpsCoordinates",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GpsCoordinates_Vehicles_VehicleId",
                table: "GpsCoordinates",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GpsCoordinates_Vehicles_VehicleId",
                table: "GpsCoordinates");

            migrationBuilder.DropPrimaryKey(
                name: "PK_GpsCoordinates",
                table: "GpsCoordinates");

            migrationBuilder.RenameTable(
                name: "GpsCoordinates",
                newName: "GpsCoordinate");

            migrationBuilder.RenameIndex(
                name: "IX_GpsCoordinates_VehicleId",
                table: "GpsCoordinate",
                newName: "IX_GpsCoordinate_VehicleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_GpsCoordinate",
                table: "GpsCoordinate",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GpsCoordinate_Vehicles_VehicleId",
                table: "GpsCoordinate",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
