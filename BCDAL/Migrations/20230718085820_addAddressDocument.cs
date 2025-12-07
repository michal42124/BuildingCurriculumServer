using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class addAddressDocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "APP_Address",
            //    columns: table => new
            //    {
            //        IDAddress = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CityID = table.Column<int>(type: "int", nullable: false),
            //        StreetID = table.Column<int>(type: "int", nullable: false),
            //        HouseNumber = table.Column<int>(type: "int", nullable: false),
            //        ApartmentNumber = table.Column<int>(type: "int", nullable: false),
            //        PoBox = table.Column<int>(type: "int", nullable: false),
            //        ZipCode = table.Column<int>(type: "int", nullable: false),
            //        neighborhoodID = table.Column<int>(type: "int", nullable: false),
            //        UserCreatedID = table.Column<int>(type: "int", nullable: false),
            //        DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UserUpdatedID = table.Column<int>(type: "int", nullable: false),
            //        DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        Comment = table.Column<int>(type: "int", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_Address", x => x.IDAddress);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "APP_DocumentTemplates",
            //    columns: table => new
            //    {
            //        DocumentTemplateID = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        SchoolID = table.Column<int>(type: "int", nullable: false),
            //        TemplateNum = table.Column<short>(type: "smallint", nullable: false),
            //        TemplateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        FillCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Template = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
            //        InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UserCreated = table.Column<int>(type: "int", nullable: false),
            //        UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UserUpdate = table.Column<int>(type: "int", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_APP_DocumentTemplates", x => x.DocumentTemplateID);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "TAB_Street",
            //    columns: table => new
            //    {
            //        IDStreet = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        CodeStreet = table.Column<int>(type: "int", nullable: false),
            //        Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        CityID = table.Column<int>(type: "int", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_TAB_Street", x => x.IDStreet);
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_Address");

            migrationBuilder.DropTable(
                name: "APP_DocumentTemplates");

            migrationBuilder.DropTable(
                name: "TAB_Street");
        }
    }
}
