using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class fix_TAB_LearningContents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_LearningContents_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_LearningContents_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.RenameColumn(
                name: "PurposeStudiesName",
                table: "TAB_LearningContents",
                newName: "LearningContentsName");

            migrationBuilder.RenameColumn(
                name: "IdPurposeStudies",
                table: "TAB_LearningContents",
                newName: "IdLearningContents");

            //migrationBuilder.CreateTable(
            //    name: "TAB_PurposeStudies",
            //    columns: table => new
            //    {
            //        IdPurposeStudies = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        PurposeStudiesName = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        schoolId = table.Column<int>(type: "int", nullable: true),
            //        UserCreatedID = table.Column<int>(type: "int", nullable: true),
            //        DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        UserUpdatedID = table.Column<int>(type: "int", nullable: true),
            //        DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_TAB_PurposeStudies", x => x.IdPurposeStudies);
            //    });

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_PurposeStudies_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "IdLearningContents",
                principalTable: "TAB_PurposeStudies",
                principalColumn: "IdPurposeStudies");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_PurposeStudies_IdPurposeLearn",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumPurposeStudies",
            //    column: "IdPurposeLearn",
            //    principalTable: "TAB_PurposeStudies",
            //    principalColumn: "IdPurposeStudies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_PurposeStudies_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_PurposeStudies_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropTable(
                name: "TAB_PurposeStudies");

            migrationBuilder.RenameColumn(
                name: "LearningContentsName",
                table: "TAB_LearningContents",
                newName: "PurposeStudiesName");

            migrationBuilder.RenameColumn(
                name: "IdLearningContents",
                table: "TAB_LearningContents",
                newName: "IdPurposeStudies");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_LearningContents_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "IdLearningContents",
                principalTable: "TAB_LearningContents",
                principalColumn: "IdPurposeStudies");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_LearningContents_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                column: "IdPurposeLearn",
                principalTable: "TAB_LearningContents",
                principalColumn: "IdPurposeStudies");
        }
    }
}
