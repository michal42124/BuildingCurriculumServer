using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class flightsFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_AAAPackages_FlightID",
                table: "AAAPackages",
                column: "FlightID");

            migrationBuilder.AddForeignKey(
                name: "FK_AAAPackages_AAA_Flights_FlightID",
                table: "AAAPackages",
                column: "FlightID",
                principalTable: "AAA_Flights",
                principalColumn: "IdFlight");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AAAPackages_AAA_Flights_FlightID",
                table: "AAAPackages");

            migrationBuilder.DropIndex(
                name: "IX_AAAPackages_FlightID",
                table: "AAAPackages");
        }
    }
}
