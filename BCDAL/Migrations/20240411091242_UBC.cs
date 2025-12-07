using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class UBC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AddressID",
                schema: "Curr",
                table: "APP_BuildingCurriculum");

            migrationBuilder.DropColumn(
                name: "PurposeStudies",
                schema: "Curr",
                table: "APP_BuildingCurriculum");

            //migrationBuilder.AddColumn<int>(
            //    name: "IdLearningStyle",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumTypeLearn",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_APP_BuildingCurriculumTypeLearn_IdLearningStyle",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumTypeLearn",
            //    column: "IdLearningStyle");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_APP_BuildingCurriculumTypeLearn_T_LearningStyle_IdLearningStyle",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumTypeLearn",
            //    column: "IdLearningStyle",
            //    principalTable: "T_LearningStyle",
            //    principalColumn: "IDLearningStyle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumTypeLearn_T_LearningStyle_IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumTypeLearn_IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropColumn(
                name: "IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.AddColumn<int>(
                name: "AddressID",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PurposeStudies",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
