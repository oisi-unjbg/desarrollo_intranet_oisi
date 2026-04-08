using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_04062020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NonTeachingLoadSchedules_NonTeachingLoads_NonTeachingLoadId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringAttendances_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringMessages_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringSessions_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_Tutors_Teachers_TeacherId",
                schema: "Tutoring",
                table: "Tutors");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropTable(
                name: "TeacherAcademicCharges");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tutors",
                schema: "Tutoring",
                table: "Tutors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_NonTeachingLoadSchedules",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropIndex(
                name: "IX_NonTeachingLoadSchedules_NonTeachingLoadId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                schema: "Tutoring",
                table: "Tutors");

            migrationBuilder.DropColumn(
                name: "EndTime",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "NonTeachingLoadId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "StartTime",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "WeekDay",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "TimeElapsed",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Tutoring",
                table: "Tutors",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsValidated",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Observation",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeacherId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidationDateTime",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "ExamResolutions",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "TimeElapsed",
                schema: "Laurassia",
                table: "ExamResolutions",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<string>(
                name: "File",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observations",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Resolution",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tutors",
                schema: "Tutoring",
                table: "Tutors",
                column: "UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TeacherAcademicCharges",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "NonTeachingLoadSchedules",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    NonTeachingLoadId = table.Column<Guid>(nullable: false),
                    StartTime = table.Column<TimeSpan>(nullable: false),
                    EndTime = table.Column<TimeSpan>(nullable: false),
                    WeekDay = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NonTeachingLoadSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NonTeachingLoadSchedules_NonTeachingLoads_NonTeachingLoadId",
                        column: x => x.NonTeachingLoadId,
                        principalSchema: "TeachingManagement",
                        principalTable: "NonTeachingLoads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAcademicCharges_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAcademicCharges_TermId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionStates_QuestionId",
                schema: "Laurassia",
                table: "QuestionStates",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_NonTeachingLoadSchedules_NonTeachingLoadId",
                schema: "TeachingManagement",
                table: "NonTeachingLoadSchedules",
                column: "NonTeachingLoadId");

            migrationBuilder.AddForeignKey(
                name: "FK_QuestionStates_VQuestions_QuestionId",
                schema: "Laurassia",
                table: "QuestionStates",
                column: "QuestionId",
                principalSchema: "Laurassia",
                principalTable: "VQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAcademicCharges_Teachers_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherAcademicCharges_Terms_TermId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringAttendances_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                column: "TutorId",
                principalSchema: "Tutoring",
                principalTable: "Tutors",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringMessages_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringMessages",
                column: "TutorId",
                principalSchema: "Tutoring",
                principalTable: "Tutors",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringSessions_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringSessions",
                column: "TutorId",
                principalSchema: "Tutoring",
                principalTable: "Tutors",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tutors_AspNetUsers_UserId",
                schema: "Tutoring",
                table: "Tutors",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                column: "TutorId",
                principalSchema: "Tutoring",
                principalTable: "Tutors",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QuestionStates_VQuestions_QuestionId",
                schema: "Laurassia",
                table: "QuestionStates");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAcademicCharges_Teachers_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherAcademicCharges_Terms_TermId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringAttendances_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringMessages_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringSessions_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringSessions");

            migrationBuilder.DropForeignKey(
                name: "FK_Tutors_AspNetUsers_UserId",
                schema: "Tutoring",
                table: "Tutors");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropTable(
                name: "NonTeachingLoadSchedules",
                schema: "TeachingManagement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tutors",
                schema: "Tutoring",
                table: "Tutors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeacherAcademicCharges",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropIndex(
                name: "IX_TeacherAcademicCharges_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropIndex(
                name: "IX_TeacherAcademicCharges_TermId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropIndex(
                name: "IX_QuestionStates_QuestionId",
                schema: "Laurassia",
                table: "QuestionStates");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Tutoring",
                table: "Tutors");

            migrationBuilder.DropColumn(
                name: "IsValidated",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "Observation",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "ValidationDateTime",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "Laurassia",
                table: "ExamResolutions");

            migrationBuilder.DropColumn(
                name: "TimeElapsed",
                schema: "Laurassia",
                table: "ExamResolutions");

            migrationBuilder.DropColumn(
                name: "File",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "Observations",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "Resolution",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.AddColumn<string>(
                name: "TeacherId",
                schema: "Tutoring",
                table: "Tutors",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "EndTime",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<Guid>(
                name: "NonTeachingLoadId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<TimeSpan>(
                name: "StartTime",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<int>(
                name: "WeekDay",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "TimeElapsed",
                schema: "Laurassia",
                table: "VExamStudents",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tutors",
                schema: "Tutoring",
                table: "Tutors",
                column: "TeacherId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_NonTeachingLoadSchedules",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "TeacherAcademicCharges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsValidated = table.Column<bool>(type: "bit", nullable: false),
                    Observation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ValidationDateTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherAcademicCharges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherAcademicCharges_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherAcademicCharges_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NonTeachingLoadSchedules_NonTeachingLoadId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                column: "NonTeachingLoadId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAcademicCharges_TeacherId",
                table: "TeacherAcademicCharges",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAcademicCharges_TermId",
                table: "TeacherAcademicCharges",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_NonTeachingLoadSchedules_NonTeachingLoads_NonTeachingLoadId",
                schema: "TeachingManagement",
                table: "TeacherAcademicCharges",
                column: "NonTeachingLoadId",
                principalSchema: "TeachingManagement",
                principalTable: "NonTeachingLoads",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringAttendances_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                column: "TutorId",
                principalSchema: "Tutoring",
                principalTable: "Tutors",
                principalColumn: "TeacherId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringMessages_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringMessages",
                column: "TutorId",
                principalSchema: "Tutoring",
                principalTable: "Tutors",
                principalColumn: "TeacherId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringSessions_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutoringSessions",
                column: "TutorId",
                principalSchema: "Tutoring",
                principalTable: "Tutors",
                principalColumn: "TeacherId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Tutors_Teachers_TeacherId",
                schema: "Tutoring",
                table: "Tutors",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_Tutors_TutorId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                column: "TutorId",
                principalSchema: "Tutoring",
                principalTable: "Tutors",
                principalColumn: "TeacherId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
