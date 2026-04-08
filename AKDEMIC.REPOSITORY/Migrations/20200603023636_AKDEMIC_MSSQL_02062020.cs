using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_02062020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "Tutoring",
                table: "Tutors",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<bool>(
                name: "IsRequired",
                schema: "Intranet",
                table: "Survey",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDirectedCourse",
                schema: "Enrollment",
                table: "Sections",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ExtraordinaryEvaluationStudents",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CourseId = table.Column<Guid>(nullable: false),
                    TeacherId = table.Column<string>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false),
                    TermId = table.Column<Guid>(nullable: false),
                    Grade = table.Column<decimal>(nullable: false),
                    Status = table.Column<byte>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraordinaryEvaluationStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtraordinaryEvaluationStudents_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "Enrollment",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtraordinaryEvaluationStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtraordinaryEvaluationStudents_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtraordinaryEvaluationStudents_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_CourseId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_StudentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_TermId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "TermId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExtraordinaryEvaluationStudents",
                schema: "Intranet");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Tutoring",
                table: "Tutors");

            migrationBuilder.DropColumn(
                name: "IsRequired",
                schema: "Intranet",
                table: "Survey");

            migrationBuilder.DropColumn(
                name: "IsDirectedCourse",
                schema: "Enrollment",
                table: "Sections");
        }
    }
}
