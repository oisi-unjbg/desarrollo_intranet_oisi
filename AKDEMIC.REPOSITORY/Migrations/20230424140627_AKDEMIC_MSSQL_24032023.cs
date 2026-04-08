using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_24032023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calendars_AspNetUsers_UserId",
                schema: "Laurassia",
                table: "Calendars");

            migrationBuilder.DropForeignKey(
                name: "FK_Consults_AspNetUsers_UserId",
                schema: "Laurassia",
                table: "Consults");

            migrationBuilder.DropForeignKey(
                name: "FK_Homework_CourseUnits_UnitId",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropForeignKey(
                name: "FK_Readings_CourseUnits_UnitId",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropForeignKey(
                name: "FK_VExams_CourseUnits_UnitId",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropForeignKey(
                name: "FK_VForum_CourseUnits_UnitId",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropTable(
                name: "EvaCourseModuleSubjectNotes",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "LoginDetails",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "EvaCourseModuleSubjects",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "Logins",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "EvaCourseModules",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "EvaCourses",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_VForum_UnitId",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropIndex(
                name: "IX_VExams_UnitId",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropIndex(
                name: "IX_SectionAnnouncements_HomeworkId",
                schema: "Laurassia",
                table: "SectionAnnouncements");

            migrationBuilder.DropIndex(
                name: "IX_SectionAnnouncements_VExamId",
                schema: "Laurassia",
                table: "SectionAnnouncements");

            migrationBuilder.DropIndex(
                name: "IX_Readings_UnitId",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropIndex(
                name: "IX_Homework_UnitId",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "Litle_Description",
                schema: "Laurassia",
                table: "Wikis");

            migrationBuilder.DropColumn(
                name: "UnitId",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "UnitId",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "UnitId",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropColumn(
                name: "UnitId",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.RenameColumn(
                name: "TotalPointsObtained2",
                schema: "Laurassia",
                table: "ExamResolutions",
                newName: "PointsBase20");

            migrationBuilder.RenameColumn(
                name: "TotalPointsObtained",
                schema: "Laurassia",
                table: "ExamResolutions",
                newName: "Points");

            migrationBuilder.RenameColumn(
                name: "MaxPoints2",
                schema: "Laurassia",
                table: "ExamResolutions",
                newName: "MaxPoints");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "Wikis",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Wikis",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "ImageRoute",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Format",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FeedbackMedium",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FeedbackLow",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "FeedbackHigh",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "VGroups",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Laurassia",
                table: "VGroups",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(120)",
                oldMaxLength: 120);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "VGroups",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                schema: "Laurassia",
                table: "VGroupFiles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                schema: "Laurassia",
                table: "VGroupFiles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "MaxComments",
                schema: "Laurassia",
                table: "VForums",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "VExams",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<bool>(
                name: "IsAbsent",
                schema: "Cafeteria",
                table: "UserCafeteriaDailyAssistances",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Answer",
                schema: "Laurassia",
                table: "SubInputs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "ImageRoute",
                schema: "Laurassia",
                table: "SubImages",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3);

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DayString",
                schema: "Laurassia",
                table: "Schedules",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "RubricItems",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR(500)");

            migrationBuilder.AlterColumn<string>(
                name: "Url",
                schema: "Laurassia",
                table: "Readings",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "Readings",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Readings",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AddColumn<string>(
                name: "ContactName",
                schema: "Cafeteria",
                table: "Providerss",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneContact",
                schema: "Cafeteria",
                table: "Providerss",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "URL",
                schema: "Laurassia",
                table: "News",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "News",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Laurassia",
                table: "News",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "URL",
                schema: "Laurassia",
                table: "Manuals",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                schema: "Laurassia",
                table: "Manuals",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "Manuals",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(140)",
                oldMaxLength: 140);

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Laurassia",
                table: "Manuals",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<bool>(
                name: "IsRecovery",
                schema: "Laurassia",
                table: "Homeworks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<string>(
                name: "Area",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "FrequentQuestions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "FrequentQuestions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1200)",
                oldMaxLength: 1200);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "ConsultTypes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "Subject",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(9)",
                oldMaxLength: 9,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(600)",
                oldMaxLength: 600);

            migrationBuilder.AlterColumn<string>(
                name: "AttachmentUrl",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "EconomicManagement",
                table: "ConceptGroups",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Choices",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Laurassia",
                table: "Calendars",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "HangoutLink",
                schema: "Laurassia",
                table: "Calendars",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ClassName",
                schema: "Laurassia",
                table: "Calendars",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Formula",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(2500)",
                oldMaxLength: 2500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Alternatives",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.CreateTable(
                name: "RecoveryHomeworkStudents",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HomeworkId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecoveryHomeworkStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecoveryHomeworkStudents_Homework_HomeworkId",
                        column: x => x.HomeworkId,
                        principalSchema: "Laurassia",
                        principalTable: "Homeworks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecoveryHomeworkStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SectionAnnouncements_HomeworkId",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                column: "HomeworkId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionAnnouncements_VExamId",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                column: "VExamId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptGroups_UserId",
                schema: "EconomicManagement",
                table: "ConceptGroups",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RecoveryHomeworkStudents_HomeworkId",
                schema: "Laurassia",
                table: "RecoveryHomeworkStudents",
                column: "HomeworkId");

            migrationBuilder.CreateIndex(
                name: "IX_RecoveryHomeworkStudents_StudentId",
                schema: "Laurassia",
                table: "RecoveryHomeworkStudents",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Calendars_AspNetUsers_UserId",
                schema: "Laurassia",
                table: "Calendars",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConceptGroups_AspNetUsers_UserId",
                schema: "EconomicManagement",
                table: "ConceptGroups",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Consults_AspNetUsers_UserId",
                schema: "Laurassia",
                table: "Consults",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Calendars_AspNetUsers_UserId",
                schema: "Laurassia",
                table: "Calendars");

            migrationBuilder.DropForeignKey(
                name: "FK_ConceptGroups_AspNetUsers_UserId",
                schema: "EconomicManagement",
                table: "ConceptGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_Consults_AspNetUsers_UserId",
                schema: "Laurassia",
                table: "Consults");

            migrationBuilder.DropTable(
                name: "RecoveryHomeworkStudents",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_SectionAnnouncements_HomeworkId",
                schema: "Laurassia",
                table: "SectionAnnouncements");

            migrationBuilder.DropIndex(
                name: "IX_SectionAnnouncements_VExamId",
                schema: "Laurassia",
                table: "SectionAnnouncements");

            migrationBuilder.DropIndex(
                name: "IX_ConceptGroups_UserId",
                schema: "EconomicManagement",
                table: "ConceptGroups");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Laurassia",
                table: "Wikis");

            migrationBuilder.DropColumn(
                name: "MaxComments",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "IsAbsent",
                schema: "Cafeteria",
                table: "UserCafeteriaDailyAssistances");

            migrationBuilder.DropColumn(
                name: "ContactName",
                schema: "Cafeteria",
                table: "Providerss");

            migrationBuilder.DropColumn(
                name: "PhoneContact",
                schema: "Cafeteria",
                table: "Providerss");

            migrationBuilder.DropColumn(
                name: "IsRecovery",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "EconomicManagement",
                table: "ConceptGroups");

            migrationBuilder.RenameColumn(
                name: "PointsBase20",
                schema: "Laurassia",
                table: "ExamResolutions",
                newName: "TotalPointsObtained2");

            migrationBuilder.RenameColumn(
                name: "Points",
                schema: "Laurassia",
                table: "ExamResolutions",
                newName: "TotalPointsObtained");

            migrationBuilder.RenameColumn(
                name: "MaxPoints",
                schema: "Laurassia",
                table: "ExamResolutions",
                newName: "MaxPoints2");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "Wikis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Litle_Description",
                schema: "Laurassia",
                table: "Wikis",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ImageRoute",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Format",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FeedbackMedium",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FeedbackLow",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FeedbackHigh",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "VQuestions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "VGroups",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Laurassia",
                table: "VGroups",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "VGroups",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                schema: "Laurassia",
                table: "VGroupFiles",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                schema: "Laurassia",
                table: "VGroupFiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UnitId",
                schema: "Laurassia",
                table: "VForums",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "VExams",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UnitId",
                schema: "Laurassia",
                table: "VExams",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Answer",
                schema: "Laurassia",
                table: "SubInputs",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ImageRoute",
                schema: "Laurassia",
                table: "SubImages",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DayString",
                schema: "Laurassia",
                table: "Schedules",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "RubricItems",
                type: "VARCHAR(500)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Url",
                schema: "Laurassia",
                table: "Readings",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "Readings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Readings",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UnitId",
                schema: "Laurassia",
                table: "Readings",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "URL",
                schema: "Laurassia",
                table: "News",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "News",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Laurassia",
                table: "News",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "URL",
                schema: "Laurassia",
                table: "Manuals",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                schema: "Laurassia",
                table: "Manuals",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "Manuals",
                type: "nvarchar(140)",
                maxLength: 140,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Laurassia",
                table: "Manuals",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UnitId",
                schema: "Laurassia",
                table: "Homeworks",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Area",
                schema: "Laurassia",
                table: "GeneralAnnouncements",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Laurassia",
                table: "FrequentQuestions",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "FrequentQuestions",
                type: "nvarchar(1200)",
                maxLength: 1200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "ConsultTypes",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Subject",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(9)",
                maxLength: 9,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Message",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(600)",
                maxLength: 600,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AttachmentUrl",
                schema: "Laurassia",
                table: "Consults",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Choices",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Laurassia",
                table: "Calendars",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HangoutLink",
                schema: "Laurassia",
                table: "Calendars",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ClassName",
                schema: "Laurassia",
                table: "Calendars",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Formula",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                type: "nvarchar(2500)",
                maxLength: 2500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Alternatives",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "EvaCourses",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Area = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Certificate = table.Column<string>(type: "VARCHAR(20)", maxLength: 20, nullable: false),
                    Code = table.Column<string>(type: "VARCHAR(15)", maxLength: 15, nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "VARCHAR(900)", maxLength: 900, nullable: false),
                    Difficulty = table.Column<string>(type: "VARCHAR(20)", maxLength: 20, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Language = table.Column<string>(type: "VARCHAR(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: false),
                    Reviews = table.Column<int>(type: "int", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    State = table.Column<string>(type: "VARCHAR(3)", maxLength: 3, nullable: true),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaCourse", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Logins",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateLogin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateLogout = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Ip = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Ua = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Logins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EvaCourseModules",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "VARCHAR(70)", maxLength: 70, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaCourseModule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaCourseModule_EvaCourse_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "Laurassia",
                        principalTable: "EvaCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LoginDetails",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    LoginId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Connection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Sectionid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Segment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoginDetails_Logins_LoginId",
                        column: x => x.LoginId,
                        principalSchema: "Laurassia",
                        principalTable: "Logins",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EvaCourseModuleSubjects",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "VARCHAR(70)", maxLength: 70, nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaCourseModuleSubject", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaCourseModuleSubject_EvaCourseModule_ModuleId",
                        column: x => x.ModuleId,
                        principalSchema: "Laurassia",
                        principalTable: "EvaCourseModules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EvaCourseModuleSubjectNotes",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId1 = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Position = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Text = table.Column<string>(type: "VARCHAR(900)", maxLength: 900, nullable: false),
                    Title = table.Column<string>(type: "VARCHAR(100)", maxLength: 100, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaCourseModuleSubjectNote", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaCourseModuleSubjectNote_AspNetUsers_UserId1",
                        column: x => x.UserId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EvaCourseModuleSubjectNote_EvaCourseModuleSubject_SubjectId",
                        column: x => x.SubjectId,
                        principalSchema: "Laurassia",
                        principalTable: "EvaCourseModuleSubjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VForum_UnitId",
                schema: "Laurassia",
                table: "VForums",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_VExams_UnitId",
                schema: "Laurassia",
                table: "VExams",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionAnnouncements_HomeworkId",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                column: "HomeworkId",
                unique: true,
                filter: "[HomeworkId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SectionAnnouncements_VExamId",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                column: "VExamId",
                unique: true,
                filter: "[VExamId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Readings_UnitId",
                schema: "Laurassia",
                table: "Readings",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_UnitId",
                schema: "Laurassia",
                table: "Homeworks",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaCourseModule_CourseId",
                schema: "Laurassia",
                table: "EvaCourseModules",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaCourseModuleSubjectNote_SubjectId",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaCourseModuleSubjectNote_UserId1",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_EvaCourseModuleSubject_ModuleId",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjects",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_LoginDetails_LoginId",
                schema: "Laurassia",
                table: "LoginDetails",
                column: "LoginId");

            migrationBuilder.CreateIndex(
                name: "IX_Logins_UserId",
                schema: "Laurassia",
                table: "Logins",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Calendars_AspNetUsers_UserId",
                schema: "Laurassia",
                table: "Calendars",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Consults_AspNetUsers_UserId",
                schema: "Laurassia",
                table: "Consults",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Homework_CourseUnits_UnitId",
                schema: "Laurassia",
                table: "Homeworks",
                column: "UnitId",
                principalSchema: "Enrollment",
                principalTable: "CourseUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Readings_CourseUnits_UnitId",
                schema: "Laurassia",
                table: "Readings",
                column: "UnitId",
                principalSchema: "Enrollment",
                principalTable: "CourseUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VExams_CourseUnits_UnitId",
                schema: "Laurassia",
                table: "VExams",
                column: "UnitId",
                principalSchema: "Enrollment",
                principalTable: "CourseUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VForum_CourseUnits_UnitId",
                schema: "Laurassia",
                table: "VForums",
                column: "UnitId",
                principalSchema: "Enrollment",
                principalTable: "CourseUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
