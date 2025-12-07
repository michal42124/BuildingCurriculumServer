using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class changeDayIdtoFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "DayID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "IdDay",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.AlterColumn<int>(
                name: "DayID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
