using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class TAB_actionTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_Action_TAB_ActionType_ActionTypeIdActionType",
                table: "APP_Action");

            migrationBuilder.DropIndex(
                name: "IX_APP_Action_ActionTypeIdActionType",
                table: "APP_Action");

            migrationBuilder.RenameColumn(
                name: "ActionTypeIdActionType",
                table: "APP_Action",
                newName: "ActionTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ActionType",
                table: "APP_Action",
                newName: "ActionTypeIdActionType");

            migrationBuilder.CreateIndex(
                name: "IX_APP_Action_ActionTypeIdActionType",
                table: "APP_Action",
                column: "ActionTypeIdActionType");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_Action_TAB_ActionType_ActionTypeIdActionType",
                table: "APP_Action",
                column: "ActionTypeIdActionType",
                principalTable: "TAB_ActionType",
                principalColumn: "IdActionType",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
