using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class userPerScheduledTask : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_App_ScheduledTask_APP_Action_ActionId",
                table: "App_ScheduledTask");

            migrationBuilder.DropForeignKey(
                name: "FK_App_ScheduledTask_APP_Event_EventId",
                table: "App_ScheduledTask");

            migrationBuilder.AlterColumn<bool>(
                name: "wasDone",
                table: "App_ScheduledTask",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<string>(
                name: "LogStatus",
                table: "App_ScheduledTask",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "EventId",
                table: "App_ScheduledTask",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ActionId",
                table: "App_ScheduledTask",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "APP_UsersPerSchedueledTasks",
                columns: table => new
                {
                    IdUsersPerScheduledTask = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ScheduledTaskId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_UsersPerSchedueledTasks", x => x.IdUsersPerScheduledTask);
                    table.ForeignKey(
                        name: "FK_APP_UsersPerSchedueledTasks_APP_UserPerYearbook_UserId",
                        column: x => x.UserId,
                        principalTable: "APP_UserPerYearbook",
                        principalColumn: "IduserPerYearbook",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_APP_UsersPerSchedueledTasks_App_ScheduledTask_ScheduledTaskId",
                        column: x => x.ScheduledTaskId,
                        principalTable: "App_ScheduledTask",
                        principalColumn: "IdScheduledTask",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_APP_UsersPerSchedueledTasks_ScheduledTaskId",
                table: "APP_UsersPerSchedueledTasks",
                column: "ScheduledTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_APP_UsersPerSchedueledTasks_UserId",
                table: "APP_UsersPerSchedueledTasks",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_App_ScheduledTask_APP_Action_ActionId",
                table: "App_ScheduledTask",
                column: "ActionId",
                principalTable: "APP_Action",
                principalColumn: "IdAction");

            migrationBuilder.AddForeignKey(
                name: "FK_App_ScheduledTask_APP_Event_EventId",
                table: "App_ScheduledTask",
                column: "EventId",
                principalTable: "APP_Event",
                principalColumn: "IdEvent");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_App_ScheduledTask_APP_Action_ActionId",
                table: "App_ScheduledTask");

            migrationBuilder.DropForeignKey(
                name: "FK_App_ScheduledTask_APP_Event_EventId",
                table: "App_ScheduledTask");

            migrationBuilder.DropTable(
                name: "APP_UsersPerSchedueledTasks");

            migrationBuilder.AlterColumn<bool>(
                name: "wasDone",
                table: "App_ScheduledTask",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LogStatus",
                table: "App_ScheduledTask",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EventId",
                table: "App_ScheduledTask",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ActionId",
                table: "App_ScheduledTask",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_App_ScheduledTask_APP_Action_ActionId",
                table: "App_ScheduledTask",
                column: "ActionId",
                principalTable: "APP_Action",
                principalColumn: "IdAction",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_App_ScheduledTask_APP_Event_EventId",
                table: "App_ScheduledTask",
                column: "EventId",
                principalTable: "APP_Event",
                principalColumn: "IdEvent",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
