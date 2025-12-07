using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class ActionType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ActionTypeId",
                table: "APP_Action");

            migrationBuilder.RenameColumn(
                name: "IdActionType",
                table: "APP_Action",
                newName: "ActionTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ActionTypeId",
                table: "APP_Action",
                newName: "IdActionType");

            migrationBuilder.AddColumn<int>(
                name: "ActionType",
                table: "APP_Action",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
