using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class email_details_app_action : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BccList",
                table: "APP_Action",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CcList",
                table: "APP_Action",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DateCreated",
                table: "APP_Action",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DateUpdated",
                table: "APP_Action",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FromDisplayName",
                table: "APP_Action",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserCreated",
                table: "APP_Action",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserUpdated",
                table: "APP_Action",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "YearbookId",
                table: "APP_Action",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "closedAttachment",
                table: "APP_Action",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "closedPrivateAttachment",
                table: "APP_Action",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "mailContent",
                table: "APP_Action",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "mailSubject",
                table: "APP_Action",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "openPrivateAttachment",
                table: "APP_Action",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BccList",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "CcList",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "DateCreated",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "DateUpdated",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "FromDisplayName",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "UserCreated",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "UserUpdated",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "YearbookId",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "closedAttachment",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "closedPrivateAttachment",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "mailContent",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "mailSubject",
                table: "APP_Action");

            migrationBuilder.DropColumn(
                name: "openPrivateAttachment",
                table: "APP_Action");
        }
    }
}
