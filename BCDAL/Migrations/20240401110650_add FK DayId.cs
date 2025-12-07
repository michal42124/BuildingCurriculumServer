using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class addFKDayId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumDay_DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                column: "DayId");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumDay_T_Days_DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                column: "DayId",
                principalSchema: "Curr",
                principalTable: "T_Days",
                principalColumn: "IdDay");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumDay_T_Days_DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumDay_DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropColumn(
                name: "DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");
        }
    }
}
