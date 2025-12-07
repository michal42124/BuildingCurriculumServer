using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class SchemaAndNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_APP_MeetingTimes_APP_GroupSemesterPerCourse_GroupSemesterPerCourseID",
            //    table: "APP_MeetingTimes");

            //migrationBuilder.DropTable(
            //    name: "APP_Course");

            //migrationBuilder.DropTable(
            //    name: "APP_DocumentTemplates");

            //migrationBuilder.DropTable(
            //    name: "APP_Profession");

            //migrationBuilder.DropTable(
            //    name: "TAB_Street");

            migrationBuilder.DropColumn(
                name: "AddressID",
                table: "APP_BuildingCurriculum");

            migrationBuilder.EnsureSchema(
                name: "Curr");

            migrationBuilder.RenameTable(
                name: "T_RestrictionType",
                newName: "T_RestrictionType",
                newSchema: "Curr");

            //migrationBuilder.RenameTable(
            //    name: "T_Field",
            //    newName: "T_Field",
            //    newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "T_CourseField",
                newName: "T_CourseField",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_MeetingTimes",
                newName: "APP_MeetingTimes",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_Location",
                newName: "APP_Location",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_DraftBuildingCurriculumStudent",
                newName: "APP_DraftBuildingCurriculumStudent",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_CourseRestrictions",
                newName: "APP_CourseRestrictions",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_CourseConditionRestriction",
                newName: "APP_CourseConditionRestriction",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumTypeLearn",
                newName: "APP_BuildingCurriculumTypeLearn",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumTime",
                newName: "APP_BuildingCurriculumTime",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumStudent",
                newName: "APP_BuildingCurriculumStudent",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumRestrictions",
                newName: "APP_BuildingCurriculumRestrictions",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumPurposeStudies",
                newName: "APP_BuildingCurriculumPurposeStudies",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumDay",
                newName: "APP_BuildingCurriculumDay",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumCourse",
                newName: "APP_BuildingCurriculumCourse",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumContents",
                newName: "APP_BuildingCurriculumContents",
                newSchema: "Curr");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculum",
                newName: "APP_BuildingCurriculum",
                newSchema: "Curr");

            migrationBuilder.RenameColumn(
                name: "UserID",
                schema: "Curr",
                table: "APP_DraftBuildingCurriculumStudent",
                newName: "StudentID");

            migrationBuilder.RenameColumn(
                name: "UserID",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                newName: "StudentID");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FromDate",
                table: "APP_GroupSemesterPerCourse",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            //migrationBuilder.AlterColumn<int>(
            //    name: "Type",
            //    schema: "Curr",
            //    table: "T_Field",
            //    type: "int",
            //    nullable: true,
            //    oldClrType: typeof(int),
            //    oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "TableName",
                schema: "Curr",
                table: "T_CourseField",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "GroupSemesterPerCourseID",
                schema: "Curr",
                table: "APP_MeetingTimes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "AddressID",
                schema: "Curr",
                table: "APP_Location",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_DraftBuildingCurriculumStudent",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_DraftBuildingCurriculumStudent",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_DraftBuildingCurriculumStudent",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_DraftBuildingCurriculumStudent",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_CourseRestrictions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_CourseRestrictions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_CourseRestrictions",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_CourseRestrictions",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<short>(
                name: "CourseFieldID",
                schema: "Curr",
                table: "APP_CourseConditionRestriction",
                type: "smallint",
                nullable: true,
                oldClrType: typeof(short),
                oldType: "smallint");

            migrationBuilder.AddColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_CourseConditionRestriction",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_CourseConditionRestriction",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_CourseConditionRestriction",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_CourseConditionRestriction",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumStudent",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "Smaller_than",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "Required",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<short>(
                name: "Percentage",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "smallint",
                nullable: true,
                oldClrType: typeof(short),
                oldType: "smallint");

            migrationBuilder.AlterColumn<float>(
                name: "Min",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<float>(
                name: "Max",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<short>(
                name: "FieldID",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "smallint",
                nullable: true,
                oldClrType: typeof(short),
                oldType: "smallint");

            migrationBuilder.AlterColumn<int>(
                name: "Equal",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "Bigger_than",
                schema: "Curr",
                table: "APP_BuildingCurriculumRestrictions",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<float>(
                name: "MinPurposePercent",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<float>(
                name: "MinPurposeHour",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<float>(
                name: "MinimumContentPercentage",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<float>(
                name: "MinimumContentHours",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<float>(
                name: "SumDiscount",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<int>(
                name: "RoomID",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<float>(
                name: "PercentageDiscount",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<float>(
                name: "Payment",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<float>(
                name: "MinPrice",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<float>(
                name: "MinHours",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<float>(
                name: "MaxPrice",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<float>(
                name: "MaxHours",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "BuildingCurriculumName",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "LocationID",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculum_LocationID",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                column: "LocationID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculum_APP_Location_LocationID",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                column: "LocationID",
                principalSchema: "Curr",
                principalTable: "APP_Location",
                principalColumn: "IDLocation");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_MeetingTimes_APP_GroupSemesterPerCourse_GroupSemesterPerCourseID",
                schema: "Curr",
                table: "APP_MeetingTimes",
                column: "GroupSemesterPerCourseID",
                principalTable: "APP_GroupSemesterPerCourse",
                principalColumn: "IDGroupSemesterPerCourse");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculum_APP_Location_LocationID",
                schema: "Curr",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_MeetingTimes_APP_GroupSemesterPerCourse_GroupSemesterPerCourseID",
                schema: "Curr",
                table: "APP_MeetingTimes");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculum_LocationID",
                schema: "Curr",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "InsertDate",
                schema: "Curr",
                table: "APP_CourseConditionRestriction");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                schema: "Curr",
                table: "APP_CourseConditionRestriction");

            migrationBuilder.DropColumn(
                name: "UserCreated",
                schema: "Curr",
                table: "APP_CourseConditionRestriction");

            migrationBuilder.DropColumn(
                name: "UserUpdate",
                schema: "Curr",
                table: "APP_CourseConditionRestriction");

            migrationBuilder.DropColumn(
                name: "LocationID",
                schema: "Curr",
                table: "APP_BuildingCurriculum");

            migrationBuilder.RenameTable(
                name: "T_RestrictionType",
                schema: "Curr",
                newName: "T_RestrictionType");

            migrationBuilder.RenameTable(
                name: "T_Field",
                schema: "Curr",
                newName: "T_Field");

            migrationBuilder.RenameTable(
                name: "T_CourseField",
                schema: "Curr",
                newName: "T_CourseField");

            migrationBuilder.RenameTable(
                name: "APP_MeetingTimes",
                schema: "Curr",
                newName: "APP_MeetingTimes");

            migrationBuilder.RenameTable(
                name: "APP_Location",
                schema: "Curr",
                newName: "APP_Location");

            migrationBuilder.RenameTable(
                name: "APP_DraftBuildingCurriculumStudent",
                schema: "Curr",
                newName: "APP_DraftBuildingCurriculumStudent");

            migrationBuilder.RenameTable(
                name: "APP_CourseRestrictions",
                schema: "Curr",
                newName: "APP_CourseRestrictions");

            migrationBuilder.RenameTable(
                name: "APP_CourseConditionRestriction",
                schema: "Curr",
                newName: "APP_CourseConditionRestriction");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumTypeLearn",
                schema: "Curr",
                newName: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumTime",
                schema: "Curr",
                newName: "APP_BuildingCurriculumTime");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumStudent",
                schema: "Curr",
                newName: "APP_BuildingCurriculumStudent");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumRestrictions",
                schema: "Curr",
                newName: "APP_BuildingCurriculumRestrictions");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumPurposeStudies",
                schema: "Curr",
                newName: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumDay",
                schema: "Curr",
                newName: "APP_BuildingCurriculumDay");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumCourse",
                schema: "Curr",
                newName: "APP_BuildingCurriculumCourse");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumContents",
                schema: "Curr",
                newName: "APP_BuildingCurriculumContents");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculum",
                schema: "Curr",
                newName: "APP_BuildingCurriculum");

            migrationBuilder.RenameColumn(
                name: "StudentID",
                table: "APP_DraftBuildingCurriculumStudent",
                newName: "UserID");

            migrationBuilder.RenameColumn(
                name: "StudentID",
                table: "APP_BuildingCurriculumStudent",
                newName: "UserID");

            migrationBuilder.AlterColumn<DateTime>(
                name: "FromDate",
                table: "APP_GroupSemesterPerCourse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "T_Field",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TableName",
                table: "T_CourseField",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "GroupSemesterPerCourseID",
                table: "APP_MeetingTimes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AddressID",
                table: "APP_Location",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                table: "APP_DraftBuildingCurriculumStudent",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                table: "APP_DraftBuildingCurriculumStudent",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_DraftBuildingCurriculumStudent",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                table: "APP_DraftBuildingCurriculumStudent",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                table: "APP_CourseRestrictions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                table: "APP_CourseRestrictions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_CourseRestrictions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                table: "APP_CourseRestrictions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<short>(
                name: "CourseFieldID",
                table: "APP_CourseConditionRestriction",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0,
                oldClrType: typeof(short),
                oldType: "smallint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                table: "APP_BuildingCurriculumTime",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                table: "APP_BuildingCurriculumTime",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                table: "APP_BuildingCurriculumTime",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                table: "APP_BuildingCurriculumStudent",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                table: "APP_BuildingCurriculumStudent",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_BuildingCurriculumStudent",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                table: "APP_BuildingCurriculumStudent",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDate",
                table: "APP_BuildingCurriculumRestrictions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Smaller_than",
                table: "APP_BuildingCurriculumRestrictions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "Required",
                table: "APP_BuildingCurriculumRestrictions",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<short>(
                name: "Percentage",
                table: "APP_BuildingCurriculumRestrictions",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0,
                oldClrType: typeof(short),
                oldType: "smallint",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "Min",
                table: "APP_BuildingCurriculumRestrictions",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "Max",
                table: "APP_BuildingCurriculumRestrictions",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<short>(
                name: "FieldID",
                table: "APP_BuildingCurriculumRestrictions",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0,
                oldClrType: typeof(short),
                oldType: "smallint",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Equal",
                table: "APP_BuildingCurriculumRestrictions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndDate",
                table: "APP_BuildingCurriculumRestrictions",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Bigger_than",
                table: "APP_BuildingCurriculumRestrictions",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "MinPurposePercent",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "MinPurposeHour",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_BuildingCurriculumDay",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                table: "APP_BuildingCurriculumDay",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_BuildingCurriculumContents",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "MinimumContentPercentage",
                table: "APP_BuildingCurriculumContents",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "MinimumContentHours",
                table: "APP_BuildingCurriculumContents",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                table: "APP_BuildingCurriculumContents",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdate",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreated",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "UpdateDate",
                table: "APP_BuildingCurriculum",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "SumDiscount",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "RoomID",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "PercentageDiscount",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "Payment",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "MinPrice",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "MinHours",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "MaxPrice",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<float>(
                name: "MaxHours",
                table: "APP_BuildingCurriculum",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "InsertDate",
                table: "APP_BuildingCurriculum",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "BuildingCurriculumName",
                table: "APP_BuildingCurriculum",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AddressID",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "APP_Course",
                columns: table => new
                {
                    IDCourse = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AlternateCode = table.Column<int>(type: "int", nullable: false),
                    AssociateAcademicDegree = table.Column<short>(type: "smallint", nullable: false),
                    BuildingCurriculumContentsID = table.Column<int>(type: "int", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    CapacityArmorForWaiting = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CoordinationTypeId = table.Column<int>(type: "int", nullable: false),
                    Cost = table.Column<int>(type: "int", nullable: false),
                    Credits = table.Column<float>(type: "real", nullable: false),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateUpdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EducatEnglishLevelRequired = table.Column<short>(type: "smallint", nullable: false),
                    Education = table.Column<short>(type: "smallint", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FetalAttendancePercentage = table.Column<short>(type: "smallint", nullable: false),
                    FinalGradeEducation = table.Column<short>(type: "smallint", nullable: false),
                    HebrewLevelRequired = table.Column<short>(type: "smallint", nullable: false),
                    Hours = table.Column<int>(type: "int", nullable: false),
                    HoursPerWeek = table.Column<int>(type: "int", nullable: false),
                    LearningPoints = table.Column<short>(type: "smallint", nullable: false),
                    LearningStyleID = table.Column<int>(type: "int", nullable: false),
                    MinimumScore = table.Column<float>(type: "real", nullable: false),
                    Money = table.Column<short>(type: "smallint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NoObligationAttend = table.Column<bool>(type: "bit", nullable: false),
                    OpeningConditionalOnNumberOfRegistrants = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationalAffiliation = table.Column<short>(type: "smallint", nullable: false),
                    PassingGradeGivesALevelOfHebrew = table.Column<short>(type: "smallint", nullable: false),
                    PlannedNumberOfRegistrants = table.Column<int>(type: "int", nullable: false),
                    ProfessionID = table.Column<int>(type: "int", nullable: false),
                    SchoolID = table.Column<int>(type: "int", nullable: false),
                    Season = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SubjectFurtherEducation = table.Column<short>(type: "smallint", nullable: false),
                    UniqueCodeID = table.Column<int>(type: "int", nullable: false),
                    UserCreatedID = table.Column<int>(type: "int", nullable: false),
                    UserUpdatedID = table.Column<int>(type: "int", nullable: false),
                    YearbookID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_Course", x => x.IDCourse);
                });

            migrationBuilder.CreateTable(
                name: "APP_DocumentTemplates",
                columns: table => new
                {
                    DocumentTemplateID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FillCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SchoolID = table.Column<int>(type: "int", nullable: false),
                    Template = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    TemplateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TemplateNum = table.Column<short>(type: "smallint", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserCreated = table.Column<int>(type: "int", nullable: false),
                    UserUpdate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_DocumentTemplates", x => x.DocumentTemplateID);
                });

            migrationBuilder.CreateTable(
                name: "APP_Profession",
                columns: table => new
                {
                    ProfessionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CoordinationTypeId = table.Column<int>(type: "int", nullable: true),
                    CoordinatorID = table.Column<int>(type: "int", nullable: true),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateUpdate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProfessionCategoryID = table.Column<int>(type: "int", nullable: true),
                    SchoolID = table.Column<int>(type: "int", nullable: true),
                    UniqueCodeID = table.Column<int>(type: "int", nullable: true),
                    UserCreatedID = table.Column<int>(type: "int", nullable: true),
                    UserUpdatedID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_Profession", x => x.ProfessionID);
                });

            migrationBuilder.CreateTable(
                name: "TAB_Street",
                columns: table => new
                {
                    IDStreet = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityID = table.Column<int>(type: "int", nullable: false),
                    CodeStreet = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TAB_Street", x => x.IDStreet);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_APP_MeetingTimes_APP_GroupSemesterPerCourse_GroupSemesterPerCourseID",
                table: "APP_MeetingTimes",
                column: "GroupSemesterPerCourseID",
                principalTable: "APP_GroupSemesterPerCourse",
                principalColumn: "GroupSemesterPerCourseID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
