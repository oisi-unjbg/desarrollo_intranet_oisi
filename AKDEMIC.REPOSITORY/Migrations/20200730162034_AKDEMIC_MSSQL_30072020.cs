using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_30072020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerProfessionalSchools",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerOtherStudies",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerDiplomates",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "SubQuestions",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "Answer",
                schema: "Laurassia",
                table: "SubQuestions",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AddColumn<Guid>(
                name: "EvaluationReportId",
                schema: "Intranet",
                table: "AcademicHistories",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "Evaluations",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Enrollment",
                table: "Evaluations",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedCredits",
                schema: "Admission",
                table: "Postulants",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BachelorOrGraduate",
                schema: "Admission",
                table: "Postulants",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "GraduationAcademicProgam",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GraduationSchool",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GraduationUniversity",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InternalAcademicProgram",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InternalApprovedCredits",
                schema: "Admission",
                table: "Postulants",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "InternalLastEnrolledTerm",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastEnrolledTermExternal",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LastEnrolledYear",
                schema: "Admission",
                table: "Postulants",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OriginAcademicProgam",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OriginUniversity",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Sport",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudyTerm",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "StudyTermPNP",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AcademicHistories_EvaluationReportId",
                schema: "Intranet",
                table: "AcademicHistories",
                column: "EvaluationReportId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicHistories_EvaluationReports_EvaluationReportId",
                schema: "Intranet",
                table: "AcademicHistories",
                column: "EvaluationReportId",
                principalSchema: "Intranet",
                principalTable: "EvaluationReports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicHistories_EvaluationReports_EvaluationReportId",
                schema: "Intranet",
                table: "AcademicHistories");

            migrationBuilder.DropIndex(
                name: "IX_AcademicHistories_EvaluationReportId",
                schema: "Intranet",
                table: "AcademicHistories");

            migrationBuilder.DropColumn(
                name: "EvaluationReportId",
                schema: "Intranet",
                table: "AcademicHistories");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Enrollment",
                table: "Evaluations");

            migrationBuilder.DropColumn(
                name: "ApprovedCredits",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "BachelorOrGraduate",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "GraduationAcademicProgam",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "GraduationSchool",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "GraduationUniversity",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "InternalAcademicProgram",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "InternalApprovedCredits",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "InternalLastEnrolledTerm",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "LastEnrolledTermExternal",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "LastEnrolledYear",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "OriginAcademicProgam",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "OriginUniversity",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "Sport",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "StudyTerm",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "StudyTermPNP",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerProfessionalSchools",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerOtherStudies",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerDiplomates",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "SubQuestions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "Answer",
                schema: "Laurassia",
                table: "SubQuestions",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "Evaluations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 100);
        }
    }
}
