using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class createtabletaskscheduling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APP_TaskScheduling",
                columns: table => new
                {
                    TaskSchedulingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShippingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    beforeORafter = table.Column<short>(type: "smallint", nullable: false),
                    eventID = table.Column<int>(type: "int", nullable: false),
                    TimeTypeID = table.Column<int>(type: "int", nullable: false),
                    amountOfTime = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_TaskScheduling", x => x.TaskSchedulingId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_TaskScheduling");
        }
    }
}
