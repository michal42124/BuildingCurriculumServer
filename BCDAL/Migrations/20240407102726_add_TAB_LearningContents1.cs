using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class add_TAB_LearningContents1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DayID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                newName: "DayId");

            migrationBuilder.AddColumn<int>(
                name: "IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "int",
                nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "IdPurposeLearn",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumPurposeStudies",
            //    type: "int",
            //    nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: true);

            //migrationBuilder.CreateTable(
            //    name: "T_Days",
            //    schema: "Curr",
            //    columns: table => new
            //    {
            //        IdDay = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        DayName = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_T_Days", x => x.IdDay);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "T_LearningStyle",
            //    columns: table => new
            //    {
            //        IDLearningStyle = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_T_LearningStyle", x => x.IDLearningStyle);
            //    });

            migrationBuilder.CreateTable(
                name: "TAB_LearningContents",
                columns: table => new
                {
                    IdPurposeStudies = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PurposeStudiesName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    schoolId = table.Column<int>(type: "int", nullable: true),
                    UserCreatedID = table.Column<int>(type: "int", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUpdatedID = table.Column<int>(type: "int", nullable: true),
                    DateUpdated = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TAB_LearningContents", x => x.IdPurposeStudies);
                });

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumTypeLearn_IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                column: "IdLearningStyle");

            //migrationBuilder.CreateIndex(
            //    name: "IX_APP_BuildingCurriculumPurposeStudies_IdPurposeLearn",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumPurposeStudies",
            //    column: "IdPurposeLearn");

            //migrationBuilder.CreateIndex(
            //    name: "IX_APP_BuildingCurriculumDay_DayId",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumDay",
            //    column: "DayId");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumContents_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "IdLearningContents");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_LearningContents_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "IdLearningContents",
                principalTable: "TAB_LearningContents",
                principalColumn: "IdPurposeStudies");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_APP_BuildingCurriculumDay_T_Days_DayId",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumDay",
            //    column: "DayId",
            //    principalSchema: "Curr",
            //    principalTable: "T_Days",
            //    principalColumn: "IdDay");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_LearningContents_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                column: "IdPurposeLearn",
                principalTable: "TAB_LearningContents",
                principalColumn: "IdPurposeStudies");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumTypeLearn_T_LearningStyle_IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                column: "IdLearningStyle",
                principalTable: "T_LearningStyle",
                principalColumn: "IDLearningStyle");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumContents_TAB_LearningContents_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumDay_T_Days_DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_LearningContents_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumTypeLearn_T_LearningStyle_IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropTable(
                name: "T_Days",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "T_LearningStyle");

            migrationBuilder.DropTable(
                name: "TAB_LearningContents");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumTypeLearn_IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumPurposeStudies_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumDay_DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumContents_IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.DropColumn(
                name: "IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropColumn(
                name: "IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropColumn(
                name: "IdLearningContents",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.RenameColumn(
                name: "DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                newName: "DayID");

            migrationBuilder.AlterColumn<int>(
                name: "DayID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
