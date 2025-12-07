using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class action_changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "openPrivateAttachment",
                table: "APP_Action",
                newName: "OpenPrivateAttachment");

            migrationBuilder.RenameColumn(
                name: "mailSubject",
                table: "APP_Action",
                newName: "MailSubject");

            migrationBuilder.RenameColumn(
                name: "closedPrivateAttachment",
                table: "APP_Action",
                newName: "ClosedPrivateAttachment");

            migrationBuilder.RenameColumn(
                name: "closedAttachment",
                table: "APP_Action",
                newName: "ClosedAttachment");

            migrationBuilder.RenameColumn(
                name: "mailContent",
                table: "APP_Action",
                newName: "MailBody");

            migrationBuilder.RenameColumn(
                name: "TaskName",
                table: "APP_Action",
                newName: "ActionName");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateUpdated",
                table: "APP_Action",
                type: "datetime",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateCreated",
                table: "APP_Action",
                type: "datetime",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            //migrationBuilder.CreateTable(
            //    name: "APP_ContactInformation",
            //    columns: table => new
            //    {
            //        IdcontactInformation = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        TelephoneNumber1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        TelephoneNumber2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        PhoneNumber1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        PhoneNumber2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        PhoneNumber3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        FaxNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        UserCreatedId = table.Column<int>(type: "int", nullable: true),
            //        DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        UserUpdatedId = table.Column<int>(type: "int", nullable: true),
            //        DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        IsMobile = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Job = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        AddressId = table.Column<int>(type: "int", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_ContactInformation", x => x.IdcontactInformation);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_APP_UserPerSchool_ContactInformationId",
            //    table: "APP_UserPerSchool",
            //    column: "ContactInformationId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_APP_UserPerSchool_APP_ContactInformation_ContactInformationId",
            //    table: "APP_UserPerSchool",
            //    column: "ContactInformationId",
            //    principalTable: "APP_ContactInformation",
            //    principalColumn: "IdcontactInformation");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_UserPerSchool_APP_ContactInformation_ContactInformationId",
                table: "APP_UserPerSchool");

            migrationBuilder.DropTable(
                name: "APP_ContactInformation");

            migrationBuilder.DropIndex(
                name: "IX_APP_UserPerSchool_ContactInformationId",
                table: "APP_UserPerSchool");

            migrationBuilder.RenameColumn(
                name: "OpenPrivateAttachment",
                table: "APP_Action",
                newName: "openPrivateAttachment");

            migrationBuilder.RenameColumn(
                name: "MailSubject",
                table: "APP_Action",
                newName: "mailSubject");

            migrationBuilder.RenameColumn(
                name: "ClosedPrivateAttachment",
                table: "APP_Action",
                newName: "closedPrivateAttachment");

            migrationBuilder.RenameColumn(
                name: "ClosedAttachment",
                table: "APP_Action",
                newName: "closedAttachment");

            migrationBuilder.RenameColumn(
                name: "MailBody",
                table: "APP_Action",
                newName: "mailContent");

            migrationBuilder.RenameColumn(
                name: "ActionName",
                table: "APP_Action",
                newName: "TaskName");

            migrationBuilder.AlterColumn<int>(
                name: "DateUpdated",
                table: "APP_Action",
                type: "int",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DateCreated",
                table: "APP_Action",
                type: "int",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }
    }
}
