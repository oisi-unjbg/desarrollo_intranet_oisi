using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_24032021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRecovery",
                schema: "Laurassia",
                table: "VExams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ComplianceRevalidationCriteria",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DegreeSustentationDate",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsOriginal",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessDegreeDate",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SineaceAcreditation",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "SineaceAcreditationDegreeModalityEndDate",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SineaceAcreditationDegreeModalityStartDate",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SineaceAcreditationEndDate",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SineaceAcreditationStartDate",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SustainabilityMode",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "RecoveryExamStudents",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ExamId = table.Column<Guid>(nullable: false),
                    StudentId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecoveryExamStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecoveryExamStudents_VExams_ExamId",
                        column: x => x.ExamId,
                        principalSchema: "Laurassia",
                        principalTable: "VExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RecoveryExamStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecoveryExamStudents_ExamId",
                schema: "Laurassia",
                table: "RecoveryExamStudents",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_RecoveryExamStudents_StudentId",
                schema: "Laurassia",
                table: "RecoveryExamStudents",
                column: "StudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecoveryExamStudents",
                schema: "Laurassia");

            migrationBuilder.DropColumn(
                name: "IsRecovery",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "ComplianceRevalidationCriteria",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "DegreeSustentationDate",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "IsOriginal",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "ProcessDegreeDate",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "SineaceAcreditation",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "SineaceAcreditationDegreeModalityEndDate",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "SineaceAcreditationDegreeModalityStartDate",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "SineaceAcreditationEndDate",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "SineaceAcreditationStartDate",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "SustainabilityMode",
                schema: "Degree",
                table: "RegistryPatterns");
        }
    }
}
