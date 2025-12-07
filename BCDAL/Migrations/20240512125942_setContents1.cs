using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class setContents1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_PurposeStudies_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_LearningContents_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "IdLearningContents",
                principalTable: "TAB_LearningContents",
                principalColumn: "IdLearningContents");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_LearningContents_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_PurposeStudies_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "IdLearningContents",
                principalTable: "TAB_PurposeStudies",
                principalColumn: "IdPurposeStudies");
        }
    }
}
