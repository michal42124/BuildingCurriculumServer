using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class UBCS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPasport",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent");

            migrationBuilder.DropColumn(
                name: "MyProperty",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent");

            migrationBuilder.DropColumn(
                name: "TZ",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent");

            migrationBuilder.RenameColumn(
                name: "StudentID",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "StudentId");

            migrationBuilder.RenameColumn(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "TimeId");

            migrationBuilder.RenameColumn(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "DayId");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "DateUpdated");

            migrationBuilder.RenameColumn(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "DateCreated");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StudentId",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "StudentID");

            migrationBuilder.RenameColumn(
                name: "TimeId",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "UserUpdate");

            migrationBuilder.RenameColumn(
                name: "DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "UserCreated");

            migrationBuilder.RenameColumn(
                name: "DateUpdated",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "DateCreated",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "InsertDate");

            migrationBuilder.AddColumn<bool>(
                name: "IsPasport",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MyProperty",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PaymentId",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "TZ",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
