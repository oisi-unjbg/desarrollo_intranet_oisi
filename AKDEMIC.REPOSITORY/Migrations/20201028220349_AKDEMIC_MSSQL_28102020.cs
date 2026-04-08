using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_28102020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ExamSegmentId",
                schema: "Laurassia",
                table: "VQuestions",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ExamSegments",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    VExamId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamSegments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExamSegments_VExams_VExamId",
                        column: x => x.VExamId,
                        principalSchema: "Laurassia",
                        principalTable: "VExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VQuestions_ExamSegmentId",
                schema: "Laurassia",
                table: "VQuestions",
                column: "ExamSegmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamSegments_VExamId",
                schema: "Laurassia",
                table: "ExamSegments",
                column: "VExamId");

            migrationBuilder.AddForeignKey(
                name: "FK_VQuestions_ExamSegments_ExamSegmentId",
                schema: "Laurassia",
                table: "VQuestions",
                column: "ExamSegmentId",
                principalSchema: "Laurassia",
                principalTable: "ExamSegments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VQuestions_ExamSegments_ExamSegmentId",
                schema: "Laurassia",
                table: "VQuestions");

            migrationBuilder.DropTable(
                name: "ExamSegments",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_VQuestions_ExamSegmentId",
                schema: "Laurassia",
                table: "VQuestions");

            migrationBuilder.DropColumn(
                name: "ExamSegmentId",
                schema: "Laurassia",
                table: "VQuestions");
        }
    }
}
