using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_26062020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SustentFileUrl",
                schema: "Laurassia",
                table: "VExamDetails",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExtraordinaryEvaluationCommittees",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TeacherId = table.Column<string>(nullable: true),
                    ExtraordinaryEvaluationStudentId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraordinaryEvaluationCommittees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluationStudents_ExtraordinaryEvaluationStudentId",
                        column: x => x.ExtraordinaryEvaluationStudentId,
                        principalSchema: "Intranet",
                        principalTable: "ExtraordinaryEvaluationStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentIncomeScores",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    StudentId = table.Column<Guid>(nullable: false),
                    RegistrationNumber = table.Column<string>(nullable: true),
                    Score = table.Column<double>(nullable: false),
                    PossibleScore = table.Column<double>(nullable: false),
                    Order = table.Column<int>(nullable: false),
                    TotalStudents = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentIncomeScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentIncomeScores_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluationStudentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                column: "ExtraordinaryEvaluationStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentIncomeScores_StudentId",
                schema: "Intranet",
                table: "StudentIncomeScores",
                column: "StudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExtraordinaryEvaluationCommittees",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "StudentIncomeScores",
                schema: "Intranet");

            migrationBuilder.DropColumn(
                name: "SustentFileUrl",
                schema: "Laurassia",
                table: "VExamDetails");
        }
    }
}
