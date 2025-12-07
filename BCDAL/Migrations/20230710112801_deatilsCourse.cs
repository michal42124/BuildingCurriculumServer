using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class deatilsCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropPrimaryKey(
            //    name: "PK_Field",
            //    table: "Field");

            //migrationBuilder.RenameTable(
            //     schema: "dbo",
            //    name: "Field",
            //    newName: "T_Field",
            //     newSchema: "dbo");

            migrationBuilder.RenameColumn(
                name: "CourseID",
                table: "APP_DraftBuildingCurriculumStudent",
                newName: "GroupSemesterPerCourseID");

            migrationBuilder.RenameColumn(
                name: "CourseID",
                table: "APP_BuildingCurriculumStudent",
                newName: "GroupSemesterPerCourseID");

            migrationBuilder.RenameColumn(
                name: "CourseID",
                table: "APP_BuildingCurriculumCourse",
                newName: "GroupSemesterPerCourseID");

            //migrationBuilder.AddColumn<int>(
            //    name: "APP_BuildingCurriculumBuildingCurriculumID",
            //    table: "APP_BuildingCurriculumTime",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.AddPrimaryKey(
            //    name: "PK_T_Field",
            //    table: "T_Field",
            //    column: "FieldID");

            //migrationBuilder.AlterTable(
            //    name: "APP_GroupSemesterPerCourse",
            //    columns: table => new
            //    {
            //        GroupSemesterPerCourseID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        SemesterID = table.Column<int>(type: "int", nullable: false),
            //        CourseID = table.Column<int>(type: "int", nullable: false),
            //        GroupID = table.Column<int>(type: "int", nullable: false),
            //        Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        ToDate = table.Column<int>(type: "int", nullable: false),
            //        UserCreatedID = table.Column<int>(type: "int", nullable: false),
            //        DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UserUpdatedID = table.Column<int>(type: "int", nullable: false),
            //        DateUpdate = table.Column<DateTime>(type: "datetime2", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_GroupSemesterPerCourse", x => x.GroupSemesterPerCourseID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "APP_Profession",
            //    columns: table => new
            //    {
            //        ProfessionID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        CoordinatorID = table.Column<int>(type: "int", nullable: true),
            //        SchoolID = table.Column<int>(type: "int", nullable: true),
            //        UserCreatedID = table.Column<int>(type: "int", nullable: true),
            //        DateCreate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        UserUpdatedID = table.Column<int>(type: "int", nullable: true),
            //        DateUpdate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        ProfessionCategoryID = table.Column<int>(type: "int", nullable: true),
            //        IsActive = table.Column<bool>(type: "bit", nullable: true),
            //        UniqueCodeID = table.Column<int>(type: "int", nullable: true),
            //        CoordinationTypeId = table.Column<int>(type: "int", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_Profession", x => x.ProfessionID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "T_CourseField",
            //    columns: table => new
            //    {
            //        CourseFieldID = table.Column<short>(type: "smallint", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CourseFieldDes = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        TableName = table.Column<string>(type: "nvarchar(max)", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_T_CourseField", x => x.CourseFieldID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "T_RestrictionType",
            //    columns: table => new
            //    {
            //        RestrictionTypeID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        RestrictionTypeDes = table.Column<string>(type: "nvarchar(max)", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_T_RestrictionType", x => x.RestrictionTypeID);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_APP_BuildingCurriculumTime_APP_BuildingCurriculumBuildingCurriculumID",
            //    table: "APP_BuildingCurriculumTime",
            //    column: "APP_BuildingCurriculumBuildingCurriculumID");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_APP_BuildingCurriculumTime_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
            //    table: "APP_BuildingCurriculumTime",
            //    column: "APP_BuildingCurriculumBuildingCurriculumID",
            //    principalTable: "APP_BuildingCurriculum",
            //    principalColumn: "BuildingCurriculumID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumTime_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.DropTable(
                name: "APP_GroupSemesterPerCourse");

            migrationBuilder.DropTable(
                name: "APP_Profession");

            migrationBuilder.DropTable(
                name: "T_CourseField");

            migrationBuilder.DropTable(
                name: "T_RestrictionType");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumTime_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.DropPrimaryKey(
                name: "PK_T_Field",
                table: "T_Field");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.RenameTable(
                name: "T_Field",
                newName: "Field");

            migrationBuilder.RenameColumn(
                name: "GroupSemesterPerCourseID",
                table: "APP_DraftBuildingCurriculumStudent",
                newName: "CourseID");

            migrationBuilder.RenameColumn(
                name: "GroupSemesterPerCourseID",
                table: "APP_BuildingCurriculumStudent",
                newName: "CourseID");

            migrationBuilder.RenameColumn(
                name: "GroupSemesterPerCourseID",
                table: "APP_BuildingCurriculumCourse",
                newName: "CourseID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Field",
                table: "Field",
                column: "FieldID");
        }
    }
}
