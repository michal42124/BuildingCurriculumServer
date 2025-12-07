using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class registrant3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "App_RegistrantCities",
                schema: "Curr",
                columns: table => new
                {
                    App_RegisrantCitiesID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityId = table.Column<int>(type: "int", nullable: false),
                    BuildingCurriculumId = table.Column<int>(type: "int", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserCreated = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUpdate = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_RegistrantCities", x => x.App_RegisrantCitiesID);
                });

            migrationBuilder.CreateTable(
                name: "App_RegistrantRestrictions",
                schema: "Curr",
                columns: table => new
                {
                    RegistrantRestrictionsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BuildingCurriculumId = table.Column<int>(type: "int", nullable: true),
                    Man = table.Column<bool>(type: "bit", nullable: true),
                    Woman = table.Column<bool>(type: "bit", nullable: true),
                    FromAge = table.Column<int>(type: "int", nullable: true),
                    ToAge = table.Column<int>(type: "int", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserCreated = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUpdate = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_RegistrantRestrictions", x => x.RegistrantRestrictionsID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "App_RegistrantCities",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "App_RegistrantRestrictions",
                schema: "Curr");
        }
    }
}
