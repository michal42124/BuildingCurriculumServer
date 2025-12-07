using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class test : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "DateCreated",
            //    table: "T_LearningStyle");

            //migrationBuilder.DropColumn(
            //    name: "DateUpdated",
            //    table: "T_LearningStyle");

            //migrationBuilder.DropColumn(
            //    name: "UserCreatedID",
            //    table: "T_LearningStyle");

            //migrationBuilder.DropColumn(
            //    name: "UserUpdatedID",
            //    table: "T_LearningStyle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateCreated",
                table: "T_LearningStyle",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateUpdated",
                table: "T_LearningStyle",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserCreatedID",
                table: "T_LearningStyle",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserUpdatedID",
                table: "T_LearningStyle",
                type: "int",
                nullable: true);
        }
    }
}
