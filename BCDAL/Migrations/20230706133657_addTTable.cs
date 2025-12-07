using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class addTTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTime",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "T_CourseField",
                columns: table => new
                {
                    CourseFieldID = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseFieldDes = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TableName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_CourseField", x => x.CourseFieldID);
                });

            migrationBuilder.CreateTable(
                name: "T_RestrictionType",
                columns: table => new
                {
                    RestrictionTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RestrictionTypeDes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_RestrictionType", x => x.RestrictionTypeID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumTime_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTime",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumTime_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTime",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumTime_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.DropTable(
                name: "T_CourseField");

            migrationBuilder.DropTable(
                name: "T_RestrictionType");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumTime_APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                table: "APP_BuildingCurriculumTime");
        }
    }
}
