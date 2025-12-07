using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class add : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APP_MeetingTimes",
                columns: table => new
                {
                    MeetingTimesID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupSemesterPerCourseID = table.Column<int>(type: "int", nullable: false),
                    MeetingDay = table.Column<short>(type: "smallint", nullable: false),
                    FromHour = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToHour = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserCreatedID = table.Column<int>(type: "int", nullable: false),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserUpdatedID = table.Column<int>(type: "int", nullable: false),
                    DateUpdate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_MeetingTimes", x => x.MeetingTimesID);
                    table.ForeignKey(
                        name: "FK_APP_MeetingTimes_APP_GroupSemesterPerCourse_GroupSemesterPerCourse",
                        column: x => x.GroupSemesterPerCourseID,
                        principalTable: "APP_GroupSemesterPerCourse",
                        principalColumn: "IDGroupSemesterPerCourse",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_APP_MeetingTimes_GroupSemesterPerCourseID",
                table: "APP_MeetingTimes",
                column: "GroupSemesterPerCourseID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_MeetingTimes");
        }
    }
}
