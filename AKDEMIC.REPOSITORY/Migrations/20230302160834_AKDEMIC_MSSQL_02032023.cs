using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_02032023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Delay",
                schema: "Preuniversitary",
                table: "PreuniversitaryAssistanceStudents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SubmissionId",
                schema: "Laurassia",
                table: "HomeworkStudents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "SubmissionStatus",
                schema: "Laurassia",
                table: "HomeworkStudents",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Turnitin",
                schema: "Laurassia",
                table: "Homeworks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Certificates",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Correlative = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Course = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Hours = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Certificates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Certificates_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SectionEvaluations",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EvaluationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Percentage = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SectionEvaluations_Evaluations_EvaluationId",
                        column: x => x.EvaluationId,
                        principalSchema: "Enrollment",
                        principalTable: "Evaluations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SectionEvaluations_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Certificates_StudentId",
                schema: "Laurassia",
                table: "Certificates",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionEvaluations_EvaluationId",
                schema: "Enrollment",
                table: "SectionEvaluations",
                column: "EvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionEvaluations_SectionId",
                schema: "Enrollment",
                table: "SectionEvaluations",
                column: "SectionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Certificates",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "SectionEvaluations",
                schema: "Enrollment");

            migrationBuilder.DropColumn(
                name: "Delay",
                schema: "Preuniversitary",
                table: "PreuniversitaryAssistanceStudents");

            migrationBuilder.DropColumn(
                name: "SubmissionId",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "SubmissionStatus",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "Turnitin",
                schema: "Laurassia",
                table: "Homeworks");
        }
    }
}
