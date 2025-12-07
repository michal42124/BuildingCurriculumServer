using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class fixTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
    
            migrationBuilder.DropPrimaryKey(
                name: "PK_Time",
                table: "Time");

            migrationBuilder.RenameTable(
                name: "Time",
                 schema: "dbo",
                newName: "APP_BuildingCurriculumTime",
                newSchema: "dbo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_APP_BuildingCurriculumTime",
                table: "APP_BuildingCurriculumTime",
                column: "BuildingCurriculumTimeID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_APP_BuildingCurriculumTime",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.RenameTable(
                name: "APP_BuildingCurriculumTime",
                newName: "Time");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Time",
                table: "Time",
                column: "BuildingCurriculumTimeID");
        }
    }
}
