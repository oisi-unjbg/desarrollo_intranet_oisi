using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_07062020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuestionStates",
                schema: "Laurassia");

            migrationBuilder.DropColumn(
                name: "Score",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "TimeElapsed",
                schema: "Laurassia",
                table: "ExamResolutions");

            migrationBuilder.AddColumn<string>(
                name: "FeedbackObtained",
                schema: "Laurassia",
                table: "VExamDetails",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsQualified",
                schema: "Laurassia",
                table: "VExamDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "MaxPoints",
                schema: "Laurassia",
                table: "VExamDetails",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PointsObtained",
                schema: "Laurassia",
                table: "VExamDetails",
                nullable: false,
                defaultValue: 0m);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FeedbackObtained",
                schema: "Laurassia",
                table: "VExamDetails");

            migrationBuilder.DropColumn(
                name: "IsQualified",
                schema: "Laurassia",
                table: "VExamDetails");

            migrationBuilder.DropColumn(
                name: "MaxPoints",
                schema: "Laurassia",
                table: "VExamDetails");

            migrationBuilder.DropColumn(
                name: "PointsObtained",
                schema: "Laurassia",
                table: "VExamDetails");

            migrationBuilder.AddColumn<decimal>(
                name: "Score",
                schema: "Laurassia",
                table: "VExamStudents",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "TimeElapsed",
                schema: "Laurassia",
                table: "ExamResolutions",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.CreateTable(
                name: "QuestionStates",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExamResolutionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FeedbackObtained = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaxPoints = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxPoints2 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PointsObtained = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PointsObtained2 = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionStates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionStates_ExamResolutions_ExamResolutionId",
                        column: x => x.ExamResolutionId,
                        principalSchema: "Laurassia",
                        principalTable: "ExamResolutions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_QuestionStates_VQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalSchema: "Laurassia",
                        principalTable: "VQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuestionStates_ExamResolutionId",
                schema: "Laurassia",
                table: "QuestionStates",
                column: "ExamResolutionId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionStates_QuestionId",
                schema: "Laurassia",
                table: "QuestionStates",
                column: "QuestionId");
        }
    }
}
