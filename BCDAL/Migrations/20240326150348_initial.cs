using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Curr");         
            migrationBuilder.CreateTable(
                name: "APP_EventsAndVacations",
                schema: "Curr",
                columns: table => new
                {
                    EventsAndVacationsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolID = table.Column<int>(type: "int", nullable: true),
                    EventName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventType = table.Column<short>(type: "smallint", nullable: true),
                    HebrewDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GregorianDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IDSemester = table.Column<int>(type: "int", nullable: true),
                    IDCourse = table.Column<int>(type: "int", nullable: true),
                    UserCreatedID = table.Column<int>(type: "int", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserUpdatedID = table.Column<int>(type: "int", nullable: true),
                    DateUpdate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_EventsAndVacations", x => x.EventsAndVacationsID);
                });



            migrationBuilder.CreateTable(
                name: "APP_Template",
                schema: "Curr",
                columns: table => new
                {
                    DocumentTemplateID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolID = table.Column<int>(type: "int", nullable: false),
                    TemplateNum = table.Column<short>(type: "smallint", nullable: false),
                    TemplateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FillCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Template = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserCreated = table.Column<int>(type: "int", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserUpdate = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_Template", x => x.DocumentTemplateID);
                });

          

           

           
            migrationBuilder.CreateTable(
                name: "T_EventsType",
                schema: "Curr",
                columns: table => new
                {
                    EventsTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_EventsType", x => x.EventsTypeID);
                });

            migrationBuilder.CreateTable(
                name: "T_Field",
                schema: "Curr",
                columns: table => new
                {
                    FieldID = table.Column<short>(type: "smallint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Table = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_Field", x => x.FieldID);
                });

           

         

           

           

           

          

          

           

          

          
          

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculum_LocationID",
                schema: "Curr",
                table: "APP_BuildingCurriculum",
                column: "LocationID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumContents_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumContents",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumDay_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumPurposeStudies_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumTime_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTime",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

            migrationBuilder.CreateIndex(
                name: "IX_APP_BuildingCurriculumTypeLearn_APP_BuildingCurriculumBuildingCurriculumID",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn",
                column: "APP_BuildingCurriculumBuildingCurriculumID");

           
            migrationBuilder.CreateIndex(
                name: "IX_APP_Location_APP_AddressIDAddress",
                schema: "Curr",
                table: "APP_Location",
                column: "APP_AddressIDAddress");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumContents",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumCourse",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumDay",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumPurposeStudies",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumRestrictions",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumStudent",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumTime",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculumTypeLearn",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_Course");

            migrationBuilder.DropTable(
                name: "APP_CourseConditionRestriction",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_DraftBuildingCurriculumStudent",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_EventsAndVacations",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_GeneralRestrictions");

            migrationBuilder.DropTable(
                name: "APP_LimitationCourses");

            migrationBuilder.DropTable(
                name: "APP_MailCoursePerGroup");

            migrationBuilder.DropTable(
                name: "APP_MailDocument");

            migrationBuilder.DropTable(
                name: "APP_MeetingTimes",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_Profession");

            migrationBuilder.DropTable(
                name: "APP_RestrictionsCode");

            migrationBuilder.DropTable(
                name: "APP_TaskScheduling");

            migrationBuilder.DropTable(
                name: "APP_Template",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_TypesOfTime");

            migrationBuilder.DropTable(
                name: "SEC_Role");

            migrationBuilder.DropTable(
                name: "SEC_UserRole");

            migrationBuilder.DropTable(
                name: "T_CourseField",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "T_EventsType",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "T_Field",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "T_RestrictionType",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "TAB_City");

            migrationBuilder.DropTable(
                name: "TAB_Street");

            migrationBuilder.DropTable(
                name: "APP_BuildingCurriculum",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_CourseRestrictions",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_GroupSemesterPerCourse");

            migrationBuilder.DropTable(
                name: "APP_Mail");

            migrationBuilder.DropTable(
                name: "APP_Location",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "APP_Address");
        }
    }
}
