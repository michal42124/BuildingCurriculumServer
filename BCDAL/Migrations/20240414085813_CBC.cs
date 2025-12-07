using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class CBC : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropForeignKey(
            //    name: "FK_APP_BuildingCurriculumContents_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumContents");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_APP_BuildingCurriculumDay_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumDay");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_APP_BuildingCurriculumPurposeStudies_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumPurposeStudies");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_APP_BuildingCurriculumTime_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumTime");

            //migrationBuilder.DropForeignKey(
            //    name: "FK_APP_BuildingCurriculumTypeLearn_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumTypeLearn_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumTime_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumPurposeStudies_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumDay_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropIndex(
                name: "IX_APP_BuildingCurriculumContents_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropColumn(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.DropColumn(
                name: "CurriculumNum",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents");

            migrationBuilder.AlterColumn<float>(
                name: "TypeLearnPercent",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "real",
                nullable: true,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.AlterColumn<int>(
                name: "ContentsNum",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "SchoolID",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<float>(
                name: "TypeLearnPercent",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "real",
                nullable: false,
                defaultValue: 0f,
                oldClrType: typeof(float),
                oldType: "real",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ContentsNum",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CurriculumNum",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "SchoolID",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumTypeLearn_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumTime_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumPurposeStudies_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumDay_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumContents_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumContents_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalSchema: "Curr",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumDay_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalSchema: "Curr",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalSchema: "Curr",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumTime_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalSchema: "Curr",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");

            migrationBuilder.AddForeignKey(
                name: "FK_APP_BuildingCurriculumTypeLearn_APP_BuildingCurriculum_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                column: "APP_BuildingCurriculumBuildingCurriculumID",
                principalSchema: "Curr",
                principalTable: "APP_BuildingCurriculum",
                principalColumn: "BuildingCurriculumID");
        }
    }
}
