using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class addtablesAPP_MailAPP_MailDocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "APP_Mail",
                columns: table => new
                {
                    MailID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MailDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MessageBody = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserCreated = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUpdate = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_Mail", x => x.MailID);
                });

            migrationBuilder.CreateTable(
                name: "APP_MailCoursePerGroup",
                columns: table => new
                {
                    MailCoursePerGroupID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MailID = table.Column<int>(type: "int", nullable: false),
                    GroupSemesterPerCourseID = table.Column<int>(type: "int", nullable: false),
                    App_MailMailID = table.Column<int>(type: "int", nullable: false),
                    App_GroupSemesterPerCourseIDGroupSemesterPerCourse = table.Column<int>(type: "int", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserCreated = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUpdate = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_MailCoursePerGroup", x => x.MailCoursePerGroupID);
                    table.ForeignKey(
                        name: "FK_APP_MailCoursePerGroup_APP_GroupSemesterPerCourse_App_GroupSemesterPerCourseIDGroupSemesterPerCourse",
                        column: x => x.App_GroupSemesterPerCourseIDGroupSemesterPerCourse,
                        principalTable: "APP_GroupSemesterPerCourse",
                        principalColumn: "IDGroupSemesterPerCourse",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_APP_MailCoursePerGroup_APP_Mail_App_MailMailID",
                        column: x => x.App_MailMailID,
                        principalTable: "APP_Mail",
                        principalColumn: "MailID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "APP_MailDocument",
                columns: table => new
                {
                    MailDocumentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DocumentID = table.Column<int>(type: "int", nullable: false),
                    MailID = table.Column<int>(type: "int", nullable: false),
                    App_MailMailID = table.Column<int>(type: "int", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserCreated = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUpdate = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_MailDocument", x => x.MailDocumentID);
                    table.ForeignKey(
                        name: "FK_APP_MailDocument_APP_Mail_App_MailMailID",
                        column: x => x.App_MailMailID,
                        principalTable: "APP_Mail",
                        principalColumn: "MailID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_APP_MailCoursePerGroup_App_GroupSemesterPerCourseIDGroupSemesterPerCourse",
                table: "APP_MailCoursePerGroup",
                column: "App_GroupSemesterPerCourseIDGroupSemesterPerCourse");

            migrationBuilder.CreateIndex(
                name: "IX_APP_MailCoursePerGroup_App_MailMailID",
                table: "APP_MailCoursePerGroup",
                column: "App_MailMailID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_MailDocument_App_MailMailID",
                table: "APP_MailDocument",
                column: "App_MailMailID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_MailCoursePerGroup");

            migrationBuilder.DropTable(
                name: "APP_MailDocument");

            migrationBuilder.DropTable(
                name: "APP_Mail");
        }
    }
}
