using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_07082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "WasPublished",
                schema: "Intranet",
                table: "GradeRegistrations",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "TemporalGrades",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    EvaluationId = table.Column<Guid>(nullable: false),
                    StudentSectionId = table.Column<Guid>(nullable: false),
                    Attended = table.Column<bool>(nullable: false),
                    CreatorIP = table.Column<string>(nullable: true),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemporalGrades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TemporalGrades_Evaluations_EvaluationId",
                        column: x => x.EvaluationId,
                        principalSchema: "Enrollment",
                        principalTable: "Evaluations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TemporalGrades_StudentSections_StudentSectionId",
                        column: x => x.StudentSectionId,
                        principalSchema: "Enrollment",
                        principalTable: "StudentSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TemporalGrades_EvaluationId",
                schema: "Intranet",
                table: "TemporalGrades",
                column: "EvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_TemporalGrades_StudentSectionId",
                schema: "Intranet",
                table: "TemporalGrades",
                column: "StudentSectionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TemporalGrades",
                schema: "Intranet");

            migrationBuilder.DropColumn(
                name: "WasPublished",
                schema: "Intranet",
                table: "GradeRegistrations");
        }
    }
}
