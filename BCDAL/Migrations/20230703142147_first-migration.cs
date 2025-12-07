using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class firstmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumDay_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumDay_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropColumn(
                name: "AddressID",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "BuildingCurriculumName",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "InsertDate",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "MaxHours",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "MaxPrice",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "MinHours",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "MinPrice",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "Payment",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "PercentageDiscount",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "PurposeStudies",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "RoomID",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "SchoolID",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "SumDiscount",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "UserCreated",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "UserUpdate",
                table: "APP_BuildingCurriculum");

            //migrationBuilder.AddColumn<string>(
            //    name: "Color",
            //    table: "APP_Course",
            //    type: "nvarchar(max)",
            //    nullable: false,
            //    defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "BuildingCurriculumID",
                table: "APP_BuildingCurriculumStudent",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CourseID",
                table: "APP_BuildingCurriculumStudent",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "APP_BuildingCurriculumStudent",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<short>(
                name: "Percentage",
                table: "APP_BuildingCurriculumRestrictions",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.CreateTable(
                name: "APP_DraftBuildingCurriculumStudent",
                columns: table => new
                {
                    DraftBuildingCurriculumStudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    BuildingCurriculumID = table.Column<int>(type: "int", nullable: false),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserCreated = table.Column<int>(type: "int", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserUpdate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_DraftBuildingCurriculumStudent", x => x.DraftBuildingCurriculumStudentId);
                });

            migrationBuilder.CreateTable(
                name: "T_Field",
                columns: table => new
                {
                    FieldID = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Table = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_Field", x => x.FieldID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_DraftBuildingCurriculumStudent");

            migrationBuilder.DropTable(
                name: "T_Field");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "BuildingCurriculumID",
                table: "APP_BuildingCurriculumStudent");

            migrationBuilder.DropColumn(
                name: "CourseID",
                table: "APP_BuildingCurriculumStudent");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "APP_BuildingCurriculumStudent");

            migrationBuilder.DropColumn(
                name: "Percentage",
                table: "APP_BuildingCurriculumRestrictions");

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AddressID",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BuildingCurriculumName",
                table: "APP_BuildingCurriculum",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "InsertDate",
                table: "APP_BuildingCurriculum",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<float>(
                name: "MaxHours",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MaxPrice",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinHours",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "MinPrice",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "Payment",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "PercentageDiscount",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<int>(
                name: "PurposeStudies",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RoomID",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SchoolID",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<float>(
                name: "SumDiscount",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_BuildingCurriculum",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UserCreated",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserUpdate",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumDay_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumDay_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");
        }
    }
}
