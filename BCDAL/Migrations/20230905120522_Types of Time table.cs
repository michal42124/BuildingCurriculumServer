using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class TypesofTimetable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "APP_Course",
            //    columns: table => new
            //    {
            //        IDCourse = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        BuildingCurriculumContentsID = table.Column<int>(type: "int", nullable: true),
            //        ProfessionID = table.Column<int>(type: "int", nullable: false),
            //        HoursPerWeek = table.Column<int>(type: "int", nullable: false),
            //        Hours = table.Column<int>(type: "int", nullable: false),
            //        Credits = table.Column<float>(type: "real", nullable: false),
            //        Cost = table.Column<int>(type: "int", nullable: false),
            //        MinimumScore = table.Column<float>(type: "real", nullable: false),
            //        LearningStyleID = table.Column<int>(type: "int", nullable: false),
            //        SchoolID = table.Column<int>(type: "int", nullable: false),
            //        Color = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        UserCreatedID = table.Column<int>(type: "int", nullable: false),
            //        DateCreate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UserUpdatedID = table.Column<int>(type: "int", nullable: false),
            //        DateUpdate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UniqueCodeID = table.Column<int>(type: "int", nullable: false),
            //        YearbookID = table.Column<int>(type: "int", nullable: false),
            //        Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        CoordinationTypeId = table.Column<int>(type: "int", nullable: false),
            //        OrganizationalAffiliation = table.Column<short>(type: "smallint", nullable: false),
            //        Education = table.Column<short>(type: "smallint", nullable: false),
            //        AssociateAcademicDegree = table.Column<short>(type: "smallint", nullable: false),
            //        EducatEnglishLevelRequired = table.Column<short>(type: "smallint", nullable: false),
            //        HebrewLevelRequired = table.Column<short>(type: "smallint", nullable: false),
            //        PassingGradeGivesALevelOfHebrew = table.Column<short>(type: "smallint", nullable: false),
            //        FinalGradeEducation = table.Column<short>(type: "smallint", nullable: false),
            //        Money = table.Column<short>(type: "smallint", nullable: false),
            //        AlternateCode = table.Column<int>(type: "int", nullable: false),
            //        FetalAttendancePercentage = table.Column<short>(type: "smallint", nullable: false),
            //        LearningPoints = table.Column<short>(type: "smallint", nullable: false),
            //        Capacity = table.Column<int>(type: "int", nullable: false),
            //        PlannedNumberOfRegistrants = table.Column<int>(type: "int", nullable: false),
            //        CapacityArmorForWaiting = table.Column<int>(type: "int", nullable: false),
            //        OpeningConditionalOnNumberOfRegistrants = table.Column<bool>(type: "bit", nullable: false),
            //        Season = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        SubjectFurtherEducation = table.Column<short>(type: "smallint", nullable: false),
            //        NoObligationAttend = table.Column<bool>(type: "bit", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_Course", x => x.IDCourse);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "APP_GeneralRestrictions",
            //    columns: table => new
            //    {
            //        GeneralRestrictionsID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        SchoolID = table.Column<int>(type: "int", nullable: false),
            //        MinPrice = table.Column<float>(type: "real", nullable: true),
            //        MaxPrice = table.Column<float>(type: "real", nullable: true),
            //        MinHours = table.Column<float>(type: "real", nullable: true),
            //        MaxHours = table.Column<float>(type: "real", nullable: true),
            //        InsertDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        UserCreated = table.Column<int>(type: "int", nullable: true),
            //        UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        UserUpdate = table.Column<int>(type: "int", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_GeneralRestrictions", x => x.GeneralRestrictionsID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "APP_TaskScheduling",
            //    columns: table => new
            //    {
            //        TaskSchedulingId = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        ShippingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        beforeORafter = table.Column<short>(type: "smallint", nullable: false),
            //        eventID = table.Column<int>(type: "int", nullable: false),
            //        TimeTypeID = table.Column<int>(type: "int", nullable: false),
            //        amountOfTime = table.Column<short>(type: "smallint", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_TaskScheduling", x => x.TaskSchedulingId);
            //    });

            migrationBuilder.CreateTable(
                name: "APP_TypesOfTime",
                columns: table => new
                {
                    TypesOfTimeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypesOfTimeName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_TypesOfTime", x => x.TypesOfTimeID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_Course");

            migrationBuilder.DropTable(
                name: "APP_GeneralRestrictions");

            migrationBuilder.DropTable(
                name: "APP_TaskScheduling");

            migrationBuilder.DropTable(
                name: "APP_TypesOfTime");
        }
    }
}
