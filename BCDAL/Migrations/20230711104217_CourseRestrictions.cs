using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class CourseRestrictions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APP_CourseConditionRestriction",
                columns: table => new
                {
                    CourseRestrictionsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Course1 = table.Column<int>(type: "int", nullable: false),
                    Course2 = table.Column<int>(type: "int", nullable: false),
                    schoolID = table.Column<int>(type: "int", nullable: false),
                    conditionID = table.Column<short>(type: "smallint", nullable: false),
                    CourseFieldID = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_CourseConditionRestriction", x => x.CourseRestrictionsID);
                });

            migrationBuilder.CreateTable(
                name: "APP_CourseRestrictions",
                columns: table => new
                {
                    CourseRestrictionsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Course1 = table.Column<int>(type: "int", nullable: false),
                    Course2 = table.Column<int>(type: "int", nullable: false),
                    schoolID = table.Column<int>(type: "int", nullable: false),
                    conditionID = table.Column<int>(type: "int", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserCreated = table.Column<int>(type: "int", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserUpdate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_CourseRestrictions", x => x.CourseRestrictionsID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_CourseConditionRestriction");

            migrationBuilder.DropTable(
                name: "APP_CourseRestrictions");
        }
    }
}
