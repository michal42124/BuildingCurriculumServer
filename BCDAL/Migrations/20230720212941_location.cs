using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class location : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "neighborhoodID",
                table: "APP_Address",
                newName: "NeighborhoodID");

            migrationBuilder.CreateTable(
                name: "APP_Location",
                columns: table => new
                {
                    IDLocation = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NameLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Building = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Floor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<int>(type: "int", nullable: true),
                    Wing = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddressID = table.Column<int>(type: "int", nullable: false),
                    APP_AddressIDAddress = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_Location", x => x.IDLocation);
                    table.ForeignKey(
                        name: "FK_APP_Location_APP_Address_APP_AddressIDAddress",
                        column: x => x.APP_AddressIDAddress,
                        principalTable: "APP_Address",
                        principalColumn: "IDAddress");
                });

            migrationBuilder.CreateIndex(
                name: "IX_APP_Location_APP_AddressIDAddress",
                table: "APP_Location",
                column: "APP_AddressIDAddress");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_Location");

            migrationBuilder.RenameColumn(
                name: "NeighborhoodID",
                table: "APP_Address",
                newName: "neighborhoodID");
        }
    }
}
