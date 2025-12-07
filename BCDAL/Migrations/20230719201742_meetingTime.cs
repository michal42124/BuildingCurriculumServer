using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class meetingTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "UserUpdatedID",
                table: "APP_MeetingTimes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "UserCreatedID",
                table: "APP_MeetingTimes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "ToHour",
                table: "APP_MeetingTimes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "FromHour",
                table: "APP_MeetingTimes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateUpdate",
                table: "APP_MeetingTimes",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateCreate",
                table: "APP_MeetingTimes",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "UserUpdatedID",
                table: "APP_GroupSemesterPerCourse",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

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

            migrationBuilder.AddColumn<string>(
                name: "Color",
                table: "APP_GroupSemesterPerCourse",
                type: "nvarchar(max)",
                nullable: true);

            //migrationBuilder.AddColumn<bool>(
            //    name: "ConditionalOnTheNumberOfRegistrants",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "bit",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            ////    name: "Location",
            ////    table: "APP_GroupSemesterPerCourse",
            ////    type: "int",
            ////    nullable: true);

            //migrationBuilder.AddColumn<short>(
            //    name: "MaximumRegistrantsForTheCourse",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "smallint",
            //    nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "MeetingName",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "nvarchar(max)",
            //    nullable: true);

            //migrationBuilder.AddColumn<short>(
            //    name: "MinimumRegistrantsRequired",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "smallint",
            //    nullable: true);

            //migrationBuilder.AddColumn<short>(
            //    name: "NumberOfMeetings",
            //    table: "APP_GroupSemesterPerCourse",
            //    type: "smallint",
            //    nullable: true);

            //migrationBuilder.CreateTable(
            //    name: "APP_Address",
            //    columns: table => new
            //    {
            //        IDAddress = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CityID = table.Column<int>(type: "int", nullable: false),
            //        StreetID = table.Column<int>(type: "int", nullable: false),
            //        HouseNumber = table.Column<int>(type: "int", nullable: false),
            //        ApartmentNumber = table.Column<int>(type: "int", nullable: false),
            //        PoBox = table.Column<int>(type: "int", nullable: false),
            //        ZipCode = table.Column<int>(type: "int", nullable: false),
            //        neighborhoodID = table.Column<int>(type: "int", nullable: false),
            //        UserCreatedID = table.Column<int>(type: "int", nullable: false),
            //        DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UserUpdatedID = table.Column<int>(type: "int", nullable: false),
            //        DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        Comment = table.Column<int>(type: "int", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_Address", x => x.IDAddress);
            //    });

        //    migrationBuilder.CreateTable(
        //        name: "APP_DocumentTemplates",
        //        columns: table => new
        //        {
        //            DocumentTemplateID = table.Column<int>(type: "int", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            SchoolID = table.Column<int>(type: "int", nullable: false),
        //            TemplateNum = table.Column<short>(type: "smallint", nullable: false),
        //            TemplateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
        //            FillCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
        //            Template = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
        //            InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
        //            UserCreated = table.Column<int>(type: "int", nullable: false),
        //            UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
        //            UserUpdate = table.Column<int>(type: "int", nullable: false)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_APP_DocumentTemplates", x => x.DocumentTemplateID);
        //        });

        //    migrationBuilder.CreateTable(
        //        name: "TAB_Street",
        //        columns: table => new
        //        {
        //            IDStreet = table.Column<int>(type: "int", nullable: false)
        //                .Annotation("SqlServer:Identity", "1, 1"),
        //            CodeStreet = table.Column<int>(type: "int", nullable: false),
        //            Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
        //            CityID = table.Column<int>(type: "int", nullable: false)
        //        },
        //        constraints: table =>
        //        {
        //            table.PrimaryKey("PK_TAB_Street", x => x.IDStreet);
        //        });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_Address");

            migrationBuilder.DropTable(
                name: "APP_DocumentTemplates");

            migrationBuilder.DropTable(
                name: "TAB_Street");

            migrationBuilder.DropColumn(
                name: "Color",
                table: "APP_GroupSemesterPerCourse");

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
                table: "APP_MeetingTimes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "UserCreatedID",
                table: "APP_MeetingTimes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ToHour",
                table: "APP_MeetingTimes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "FromHour",
                table: "APP_MeetingTimes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateUpdate",
                table: "APP_MeetingTimes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateCreate",
                table: "APP_MeetingTimes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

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
