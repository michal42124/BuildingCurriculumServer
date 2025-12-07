using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class test1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "APP_UserPerSchool",
            //    columns: table => new
            //    {
            //        IduserPerSchool = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        UserId = table.Column<int>(type: "int", nullable: true),
            //        SchoolId = table.Column<int>(type: "int", nullable: true),
            //        UserCreatedId = table.Column<int>(type: "int", nullable: true),
            //        DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        UserUpdetedId = table.Column<int>(type: "int", nullable: true),
            //        DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        ContactInformationId = table.Column<int>(type: "int", nullable: true),
            //        IsActive = table.Column<bool>(type: "bit", nullable: true),
            //        Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        TypeUserId = table.Column<int>(type: "int", nullable: true),
            //        UniqueCodeId = table.Column<int>(type: "int", nullable: true),
            //        DateOfStartWork = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        GenderId = table.Column<short>(type: "smallint", nullable: true),
            //        BirthId = table.Column<int>(type: "int", nullable: true),
            //        StatusId = table.Column<int>(type: "int", nullable: true),
            //        ForeignLastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        ForeignFirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        PreviusName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        YearsOfEducation = table.Column<int>(type: "int", nullable: true),
            //        YearsOfSeniority = table.Column<int>(type: "int", nullable: true),
            //        DegreeId = table.Column<int>(type: "int", nullable: true),
            //        AddressId = table.Column<int>(type: "int", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_UserPerSchool", x => x.IduserPerSchool);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "APP_UserPerYearbook",
            //    columns: table => new
            //    {
            //        IduserPerYearbook = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        UserId = table.Column<int>(type: "int", nullable: true),
            //        YearbookId = table.Column<int>(type: "int", nullable: true),
            //        UserCreatedId = table.Column<int>(type: "int", nullable: true),
            //        DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        UserUpdatedId = table.Column<int>(type: "int", nullable: true),
            //        DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_UserPerYearbook", x => x.IduserPerYearbook);
            //        table.ForeignKey(
            //            name: "FK_APP_UserPerYearbook_APP_UserPerSchool_UserId",
            //            column: x => x.UserId,
            //            principalTable: "APP_UserPerSchool",
            //            principalColumn: "IduserPerSchool");
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_APP_UserPerYearbook_UserId",
            //    table: "APP_UserPerYearbook",
            //    column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_UserPerYearbook");

            migrationBuilder.DropTable(
                name: "APP_UserPerSchool");
        }
    }
}
