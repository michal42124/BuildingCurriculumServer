using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class createtableAPP_BuildingCurriculumCourseTimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APP_BuildingCurriculumCourseTimes",
                columns: table => new
                {
                    IDBuildingCurriculumCourseTimes = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupSemesterPerCoursId = table.Column<int>(type: "int", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DayId = table.Column<int>(type: "int", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserCreated = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUpdate = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_BuildingCurriculumCourseTimes", x => x.IDBuildingCurriculumCourseTimes);
                    table.ForeignKey(
                        name: "FK_APP_BuildingCurriculumCourseTimes_APP_GroupSemesterPerCourse_GroupSemesterPerCoursId",
                        column: x => x.GroupSemesterPerCoursId,
                        principalTable: "APP_GroupSemesterPerCourse",
                        principalColumn: "IDGroupSemesterPerCourse");
                    table.ForeignKey(
                        name: "FK_APP_BuildingCurriculumCourseTimes_T_Days_DayId",
                        column: x => x.DayId,
                        principalSchema: "Curr",
                        principalTable: "T_Days",
                        principalColumn: "IdDay");
                });

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumCourseTimes_DayId",
                table: "APP_BuildingCurriculumCourseTimes",
                column: "DayId");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumCourseTimes_GroupSemesterPerCoursId",
                table: "APP_BuildingCurriculumCourseTimes",
                column: "GroupSemesterPerCoursId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumCourseTimes");
        }
    }
}
