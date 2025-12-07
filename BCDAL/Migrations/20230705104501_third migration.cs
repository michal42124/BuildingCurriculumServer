using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class thirdmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
        //    migrationBuilder.AddColumn<int>(
        //        name: "BuildingCurriculumContentsID",
        //        table: "APP_Course",
        //        type: "int",
        //        nullable: false,
        //        defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BuildingCurriculumContentsID",
                table: "APP_Course");
        }
    }
}
