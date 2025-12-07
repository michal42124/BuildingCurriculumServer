using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class AddTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APP_BuildingCurriculum",
                columns: table => new
                {
                    BuildingCurriculumID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AddressID = table.Column<int>(type: "int", nullable: false),
                    SchoolID = table.Column<int>(type: "int", nullable: false),
                    BuildingCurriculumName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Payment = table.Column<float>(type: "real", nullable: false),
                    SumDiscount = table.Column<float>(type: "real", nullable: false),
                    PercentageDiscount = table.Column<float>(type: "real", nullable: false),
                    RoomID = table.Column<int>(type: "int", nullable: false),
                    PurposeStudies = table.Column<int>(type: "int", nullable: false),
                    MinPrice = table.Column<float>(type: "real", nullable: false),
                    MaxPrice = table.Column<float>(type: "real", nullable: false),
                    MinHours = table.Column<float>(type: "real", nullable: false),
                    MaxHours = table.Column<float>(type: "real", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserCreated = table.Column<int>(type: "int", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserUpdate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_BuildingCurriculum", x => x.BuildingCurriculumID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculum");
        }
    }
}
