using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class add_TAB_PurposeStudies4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumPurposeStudies_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                column: "IdPurposeLearn");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_PurposeStudies_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                column: "IdPurposeLearn",
                principalTable: "TAB_PurposeStudies",
                principalColumn: "IdPurposeStudies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_PurposeStudies_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumPurposeStudies_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");
        }
    }
}
