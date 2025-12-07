using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class addDaysfix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<int>(
            //    name: "AlternateCode",
            //    table: "APP_Course",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<short>(
            //    name: "AssociateAcademicDegree",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<int>(
            //    name: "Capacity",
            //    table: "APP_Course",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<int>(
            //    name: "CapacityArmorForWaiting",
            //    table: "APP_Course",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<short>(
            //    name: "EducatEnglishLevelRequired",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<short>(
            //    name: "Education",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "EndDate",
            //    table: "APP_Course",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            //migrationBuilder.AddColumn<short>(
            //    name: "FetalAttendancePercentage",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<short>(
            //    name: "FinalGradeEducation",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<short>(
            //    name: "HebrewLevelRequired",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<short>(
            //    name: "LearningPoints",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<short>(
            //    name: "Money",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<bool>(
            //    name: "NoObligationAttend",
            //    table: "APP_Course",
            //    type: "bit",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<bool>(
            //    name: "OpeningConditionalOnNumberOfRegistrants",
            //    table: "APP_Course",
            //    type: "bit",
            //    nullable: false,
            //    defaultValue: false);

            //migrationBuilder.AddColumn<short>(
            //    name: "OrganizationalAffiliation",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<short>(
            //    name: "PassingGradeGivesALevelOfHebrew",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            //migrationBuilder.AddColumn<int>(
            //    name: "PlannedNumberOfRegistrants",
            //    table: "APP_Course",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "Season",
            //    table: "APP_Course",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "StartDate",
            //    table: "APP_Course",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            //migrationBuilder.AddColumn<short>(
            //    name: "SubjectFurtherEducation",
            //    table: "APP_Course",
            //    type: "smallint",
            //    nullable: false,
            //    defaultValue: (short)0);

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumDay_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumDay_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropColumn(
                name: "AlternateCode",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "AssociateAcademicDegree",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "CapacityArmorForWaiting",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "EducatEnglishLevelRequired",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "Education",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "FetalAttendancePercentage",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "FinalGradeEducation",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "HebrewLevelRequired",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "LearningPoints",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "Money",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "NoObligationAttend",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "OpeningConditionalOnNumberOfRegistrants",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "OrganizationalAffiliation",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "PassingGradeGivesALevelOfHebrew",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "PlannedNumberOfRegistrants",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "Season",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "SubjectFurtherEducation",
                table: "APP_Course");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumDay");
        }
    }
}
