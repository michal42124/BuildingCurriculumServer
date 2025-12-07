using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class BuildingCurriculumPurposeStudies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "APP_BuildingCurriculumPurposeStudies",
                columns: table => new
                {
                    BuildingCurriculumPurposeStudiesID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingCurriculumId = table.Column<int>(type: "int", nullable: false),
                    MinPurposePrecent = table.Column<float>(type: "real", nullable: false),
                    MinPurposeHour = table.Column<float>(type: "real", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserCreated = table.Column<int>(type: "int", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserUpdate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_BuildingCurriculumPurposeStudies", x => x.BuildingCurriculumPurposeStudiesID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumContents_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumContents",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumContents_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumContents",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumContents_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumContents_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumContents");
        }
    }
}
