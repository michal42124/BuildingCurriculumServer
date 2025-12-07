using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class addMeetingName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AlterColumn<int>(
            //    name: "UserUpdatedID",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "int",
            //    nullable: true,
            //    oldClrType: typeof(int),
            //    oldType: "int");

            //migrationBuilder.AlterColumn<int>(
            //    name: "UserCreatedID",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "int",
            //    nullable: true,
            //    oldClrType: typeof(int),
            //    oldType: "int");

            //migrationBuilder.AlterColumn<int>(
            //    name: "ToDate",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "int",
            //    nullable: true,
            //    oldClrType: typeof(int),
            //    oldType: "int");

            //migrationBuilder.AlterColumn<int>(
            //    name: "SemesterID",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "int",
            //    nullable: true,
            //    oldClrType: typeof(int),
            //    oldType: "int");

            //migrationBuilder.AlterColumn<int>(
            //    name: "GroupID",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "int",
            //    nullable: true,
            //    oldClrType: typeof(int),
            //    oldType: "int");

            //migrationBuilder.AlterColumn<DateTime>(
            //    name: "DateUpdate",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "datetime2",
            //    nullable: true,
            //    oldClrType: typeof(DateTime),
            //    oldType: "datetime2");

            //migrationBuilder.AlterColumn<DateTime>(
            //    name: "DateCreated",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "datetime2",
            //    nullable: true,
            //    oldClrType: typeof(DateTime),
            //    oldType: "datetime2");

            //migrationBuilder.AlterColumn<string>(
            //    name: "Code",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "nvarchar(max)",
            //    nullable: true,
            //    oldClrType: typeof(string),
            //    oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "ConditionalOnTheNumberOfRegistrants",
                table: "APP_GroupSemesterPerCourse",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Location",
                table: "APP_GroupSemesterPerCourse",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "MaximumRegistrantsForTheCourse",
                table: "APP_GroupSemesterPerCourse",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MeetingName",
                table: "APP_GroupSemesterPerCourse",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "MinimumRegistrantsRequired",
                table: "APP_GroupSemesterPerCourse",
                type: "smallint",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "NumberOfMeetings",
                table: "APP_GroupSemesterPerCourse",
                type: "smallint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConditionalOnTheNumberOfRegistrants",
                table: "APP_GroupSemesterPerCourse");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "APP_GroupSemesterPerCourse");

            migrationBuilder.DropColumn(
                name: "MaximumRegistrantsForTheCourse",
                table: "APP_GroupSemesterPerCourse");

            migrationBuilder.DropColumn(
                name: "MeetingName",
                table: "APP_GroupSemesterPerCourse");

            migrationBuilder.DropColumn(
                name: "MinimumRegistrantsRequired",
                table: "APP_GroupSemesterPerCourse");

            migrationBuilder.DropColumn(
                name: "NumberOfMeetings",
                table: "APP_GroupSemesterPerCourse");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdatedID",
                table: "APP_GroupSemesterPerCourse",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreatedID",
                table: "APP_GroupSemesterPerCourse",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ToDate",
                table: "APP_GroupSemesterPerCourse",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SemesterID",
                table: "APP_GroupSemesterPerCourse",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "GroupID",
                table: "APP_GroupSemesterPerCourse",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateUpdate",
                table: "APP_GroupSemesterPerCourse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateCreated",
                table: "APP_GroupSemesterPerCourse",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "APP_GroupSemesterPerCourse",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
