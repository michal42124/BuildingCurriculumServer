using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BCDAL.Migrations
{
    /// <inheritdoc />
    public partial class task_scheduling_tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "APP_TaskScheduling");

            migrationBuilder.RenameColumn(
                name: "DayID",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                newName: "DayId");

            //migrationBuilder.AddColumn<int>(
            //    name: "IdLearningStyle",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumTypeLearn",
            //    type: "int",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "IdPurposeLearn",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumPurposeStudies",
            //    type: "int",
             //   nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "APP_Event",
                columns: table => new
                {
                    IdEvent = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EventTypeId = table.Column<int>(type: "int", nullable: false),
                    EventTimeFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EventTimeTo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_Event", x => x.IdEvent);
                });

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
                name: "TAB_ActionType",
                columns: table => new
                {
                    IdActionType = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActionTypeName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TAB_ActionType", x => x.IdActionType);
                });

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

            migrationBuilder.CreateTable(
                name: "APP_Action",
                columns: table => new
                {
                    IdAction = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdActionType = table.Column<int>(type: "int", nullable: false),
                    ActionTypeIdActionType = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_Action", x => x.IdAction);
                    table.ForeignKey(
                        name: "FK_APP_Action_TAB_ActionType_ActionTypeIdActionType",
                        column: x => x.ActionTypeIdActionType,
                        principalTable: "TAB_ActionType",
                        principalColumn: "IdActionType",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "App_ScheduledTask",
                columns: table => new
                {
                    IdScheduledTask = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TaskTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    wasDone = table.Column<bool>(type: "bit", nullable: false),
                    LogStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_App_ScheduledTask", x => x.IdScheduledTask);
                    table.ForeignKey(
                        name: "FK_App_ScheduledTask_APP_Action_ActionId",
                        column: x => x.ActionId,
                        principalTable: "APP_Action",
                        principalColumn: "IdAction",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_App_ScheduledTask_APP_Event_EventId",
                        column: x => x.EventId,
                        principalTable: "APP_Event",
                        principalColumn: "IdEvent",
                        onDelete: ReferentialAction.Cascade);
                });

            //migrationBuilder.CreateIndex(
            //    name: "IX_APP_BuildingCurriculumTypeLearn_IdLearningStyle",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumTypeLearn",
            //    column: "IdLearningStyle");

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
                name: "IX_APP_Action_ActionTypeIdActionType",
                table: "APP_Action",
                column: "ActionTypeIdActionType");

            migrationBuilder.CreateIndex(
                name: "IX_App_ScheduledTask_ActionId",
                table: "App_ScheduledTask",
                column: "ActionId");

            migrationBuilder.CreateIndex(
                name: "IX_App_ScheduledTask_EventId",
                table: "App_ScheduledTask",
                column: "EventId");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_APP_BuildingCurriculumDay_T_Days_DayId",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumDay",
            //    column: "DayId",
            //    principalSchema: "Curr",
            //    principalTable: "T_Days",
            //    principalColumn: "IdDay");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_PurposeStudies_IdPurposeLearn",
            //    schema: "Curr",
            //    table: "APP_BuildingCurriculumPurposeStudies",
            //    column: "IdPurposeLearn",
            //    principalTable: "TAB_PurposeStudies",
            //    principalColumn: "IdPurposeStudies");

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
                name: "FK_APP_BuildingCurriculumDay_T_Days_DayId",
                schema: "Curr",
                table: "APP_BuildingCurriculumDay");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumPurposeStudies_TAB_PurposeStudies_IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

            migrationBuilder.DropForeignKey(
                name: "FK_APP_BuildingCurriculumTypeLearn_T_LearningStyle_IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropTable(
                name: "App_ScheduledTask");

            migrationBuilder.DropTable(
                name: "T_Days",
                schema: "Curr");

            migrationBuilder.DropTable(
                name: "T_LearningStyle");

            migrationBuilder.DropTable(
                name: "TAB_PurposeStudies");

            migrationBuilder.DropTable(
                name: "APP_Action");

            migrationBuilder.DropTable(
                name: "APP_Event");

            migrationBuilder.DropTable(
                name: "TAB_ActionType");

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

            migrationBuilder.DropColumn(
                name: "IdLearningStyle",
                schema: "Curr",
                table: "APP_BuildingCurriculumTypeLearn");

            migrationBuilder.DropColumn(
                name: "IdPurposeLearn",
                schema: "Curr",
                table: "APP_BuildingCurriculumPurposeStudies");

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

            migrationBuilder.CreateTable(
                name: "APP_TaskScheduling",
                columns: table => new
                {
                    TaskSchedulingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ShippingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeTypeID = table.Column<int>(type: "int", nullable: true),
                    amountOfTime = table.Column<short>(type: "smallint", nullable: true),
                    beforeORafter = table.Column<short>(type: "smallint", nullable: true),
                    eventID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_APP_TaskScheduling", x => x.TaskSchedulingId);
                });
        }
    }
}
