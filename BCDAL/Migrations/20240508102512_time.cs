using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class time : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {


            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "APP_UserPerSchool",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");


            migrationBuilder.AlterColumn<TimeSpan>(
                name: "StartTime",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "time",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "EndTime",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "time",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

      

       

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumTime_APP_BuildingCurriculum_BuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                column: "BuildingCurriculumID",
                principalSchema: "Curr",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_PurposeStudies_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumCourse_APP_BuildingCurriculum_BuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumCourse_APP_GroupSemesterPerCourse_GroupSemesterPerCourseID",
                schema: "Curr",
                table: "APP_BuildingCurriculumCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumTime_APP_BuildingCurriculum_BuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_GroupSemesterPerCourse_APP_Course_CourseID",
                table: "APP_GroupSemesterPerCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_UsersPerSchedueledTasks_APP_UserPerSchool_UserId",
                table: "APP_UsersPerSchedueledTasks");

            migrationBuilder.DropIndex(
                name: "IX_APP_GroupSemesterPerCourse_CourseID",
                table: "APP_GroupSemesterPerCourse");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumTime_BuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumCourse_BuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumCourse");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumCourse_GroupSemesterPerCourseID",
                schema: "Curr",
                table: "APP_BuildingCurriculumCourse");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "APP_Course");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "APP_UserPerSchool",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(TimeSpan),
                oldType: "time",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(TimeSpan),
                oldType: "time",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumContents_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalSchema: "Curr",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumTypeLearn_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalSchema: "Curr",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_UsersPerSchedueledTasks_APP_UserPerYearbook_UserId",
                table: "APP_UsersPerSchedueledTasks",
                column: "UserId",
                principalTable: "APP_UserPerYearbook",
                principalColumn: "IduserPerYearbook",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
