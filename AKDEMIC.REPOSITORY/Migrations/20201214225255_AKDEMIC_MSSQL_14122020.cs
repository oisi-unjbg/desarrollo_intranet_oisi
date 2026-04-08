using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_14122020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TutoringAttendances_TutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringSessionStudents_TutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TutorTutoringStudents",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropIndex(
                name: "IX_TutorTutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TutoringStudents",
                schema: "Tutoring",
                table: "TutoringStudents");

            migrationBuilder.DropIndex(
                name: "IX_TutoringSessionStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents");

            migrationBuilder.DropIndex(
                name: "IX_TutoringMessages_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropIndex(
                name: "IX_TutoringAttendances_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringMessages",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringMessages",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CourseComponentId",
                schema: "TeachingManagement",
                table: "ScoreInputSchedules",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "GradeCorrections",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "GradeCorrections",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "GradeCorrections",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "GradeCorrections",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReceptionDate",
                schema: "Intranet",
                table: "EvaluationReports",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "Observation",
                schema: "Enrollment",
                table: "EnrollmentReservations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber2",
                table: "AspNetUsers",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TutorTutoringStudents",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutorId", "TutoringStudentId", "TermId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_TutoringStudents",
                schema: "Tutoring",
                table: "TutoringStudents",
                columns: new[] { "StudentId", "TermId" });

            migrationBuilder.CreateIndex(
                name: "IX_TutorTutoringStudents_TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_TutorTutoringStudents_TutoringStudentStudentId_TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" });

            migrationBuilder.CreateIndex(
                name: "IX_TutoringSessionStudents_TutoringStudentStudentId_TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" });

            migrationBuilder.CreateIndex(
                name: "IX_TutoringMessages_TutoringStudentStudentId_TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringMessages",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" });

            migrationBuilder.CreateIndex(
                name: "IX_TutoringAttendances_TutoringStudentStudentId_TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" });

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringAttendances_TutoringStudents_TutoringStudentTempId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutoringMessages",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringSessionStudents_TutoringStudents_TutoringStudentTempId2",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_Terms_TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TutoringAttendances_TutoringStudents_TutoringStudentTempId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringSessionStudents_TutoringStudents_TutoringStudentTempId2",
                schema: "Tutoring",
                table: "TutoringSessionStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_Terms_TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TutorTutoringStudents",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropIndex(
                name: "IX_TutorTutoringStudents_TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropIndex(
                name: "IX_TutorTutoringStudents_TutoringStudentStudentId_TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TutoringStudents",
                schema: "Tutoring",
                table: "TutoringStudents");

            migrationBuilder.DropIndex(
                name: "IX_TutoringSessionStudents_TutoringStudentStudentId_TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringSessionStudents");

            migrationBuilder.DropIndex(
                name: "IX_TutoringMessages_TutoringStudentStudentId_TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropIndex(
                name: "IX_TutoringAttendances_TutoringStudentStudentId_TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropColumn(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropColumn(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropColumn(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents");

            migrationBuilder.DropColumn(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringSessionStudents");

            migrationBuilder.DropColumn(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropColumn(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropColumn(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropColumn(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "GradeCorrections");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "GradeCorrections");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "GradeCorrections");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "GradeCorrections");

            migrationBuilder.DropColumn(
                name: "Observation",
                schema: "Enrollment",
                table: "EnrollmentReservations");

            migrationBuilder.DropColumn(
                name: "PhoneNumber2",
                table: "AspNetUsers");

            migrationBuilder.AlterColumn<Guid>(
                name: "CourseComponentId",
                schema: "TeachingManagement",
                table: "ScoreInputSchedules",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReceptionDate",
                schema: "Intranet",
                table: "EvaluationReports",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TutorTutoringStudents",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutorId", "TutoringStudentId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_TutoringStudents",
                schema: "Tutoring",
                table: "TutoringStudents",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TutorTutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                column: "TutoringStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TutoringSessionStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                column: "TutoringStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TutoringMessages_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringMessages",
                column: "TutoringStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TutoringAttendances_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                column: "TutoringStudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringAttendances_TutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                column: "TutoringStudentId",
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringMessages",
                column: "TutoringStudentId",
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringSessionStudents_TutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                column: "TutoringStudentId",
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                column: "TutoringStudentId",
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
