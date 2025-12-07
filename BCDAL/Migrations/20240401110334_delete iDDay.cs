using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class deleteiDDay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumDay_T_Days_IdDay",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumDay_IdDay",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropColumn(
                name: "DayID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropColumn(
                name: "IdDay",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DayID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "IdDay",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumDay_IdDay",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                column: "IdDay");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumDay_T_Days_IdDay",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                column: "IdDay",
                principalSchema: "Curr",
                principalTable: "T_Days",
                principalColumn: "IdDay");
        }
    }
}
