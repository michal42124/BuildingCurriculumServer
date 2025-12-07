using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class ForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PurposeStudies",
                table: "APP_BuildingCurriculum");

            migrationBuilder.RenameColumn(
                name: "MinPurposePrecent",
                table: "APP_BuildingCurriculumPurposeStudies",
                newName: "MinPurposePercent");

            migrationBuilder.AddColumn<int>(
                name: "Code",
                table: "T_RestrictionType",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RestrictionTypeId",
                table: "T_CourseField",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "APP_BuildingCurriculumTypeLearn",
                columns: table => new
                {
                    BuildingCurriculumTypeLearnID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingCurriculumID = table.Column<int>(type: "int", nullable: false),
                    TypeLearnPercent = table.Column<float>(type: "real", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserCreated = table.Column<int>(type: "int", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserUpdate = table.Column<int>(type: "int", nullable: false),
                    APP_BuildingCurriculumBuildingCurriculumID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_BuildingCurriculumTypeLearn", x => x.BuildingCurriculumTypeLearnID);
                    table.ForeignKey(
                        name: "FK_APP_BuildingCurriculumTypeLearn_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                        column: x => x.APP_BuildingCurriculumBuildingCurriculumID,
                        principalTable: "APP_BuildingCurriculum",
                        principalColumn: "BuildingCurriculumID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumPurposeStudies_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumPurposeStudies",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumTypeLearn_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTypeLearn",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumPurposeStudies",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumPurposeStudies_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "T_RestrictionType");

            migrationBuilder.DropColumn(
                name: "RestrictionTypeId",
                table: "T_CourseField");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.RenameColumn(
                name: "MinPurposePercent",
                table: "APP_BuildingCurriculumPurposeStudies",
                newName: "MinPurposePrecent");

            migrationBuilder.AddColumn<int>(
                name: "PurposeStudies",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
