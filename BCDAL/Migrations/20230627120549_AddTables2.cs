using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class AddTables2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APP_BuildingCurriculumCourse",
                columns: table => new
                {
                    BuildingCurriculumCourseID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingCurriculumID = table.Column<int>(type: "int", nullable: false),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserCreated = table.Column<int>(type: "int", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserUpdate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_BuildingCurriculumCourse", x => x.BuildingCurriculumCourseID);
                });

            migrationBuilder.CreateTable(
                name: "APP_BuildingCurriculumRestrictions",
                columns: table => new
                {
                    BuildingCurriculumRestrictionsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingCurriculumID = table.Column<int>(type: "int", nullable: false),
                    Min = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Max = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Required = table.Column<bool>(type: "bit", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Bigger_than = table.Column<int>(type: "int", nullable: false),
                    Smaller_than = table.Column<int>(type: "int", nullable: false),
                    Equal = table.Column<int>(type: "int", nullable: false),
                    FieldID = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_BuildingCurriculumRestrictions", x => x.BuildingCurriculumRestrictionsID);
                });

            //migrationBuilder.CreateTable(
            //    name: "APP_Course",
            //    columns: table => new
            //    {
            //        IDCourse = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        ProfessionID = table.Column<int>(type: "int", nullable: false),
            //        HoursPerWeek = table.Column<int>(type: "int", nullable: false),
            //        Hours = table.Column<int>(type: "int", nullable: false),
            //        Credits = table.Column<float>(type: "real", nullable: false),
            //        Cost = table.Column<int>(type: "int", nullable: false),
            //        MinimumScore = table.Column<float>(type: "real", nullable: false),
            //        LearningStyleID = table.Column<int>(type: "int", nullable: false),
            //        SchoolID = table.Column<int>(type: "int", nullable: false),
            //        UserCreatedID = table.Column<int>(type: "int", nullable: false),
            //        DateCreate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UserUpdatedID = table.Column<int>(type: "int", nullable: false),
            //        DateUpdate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UniqueCodeID = table.Column<int>(type: "int", nullable: false),
            //        YearbookID = table.Column<int>(type: "int", nullable: false),
            //        Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        CoordinationTypeId = table.Column<int>(type: "int", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_Course", x => x.IDCourse);
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumCourse");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumRestrictions");

            migrationBuilder.DropTable(
                name: "APP_Course");
        }
    }
}
