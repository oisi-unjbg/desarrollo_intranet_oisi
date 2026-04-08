using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_16062020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UrlConference",
                schema: "Tutoring",
                table: "TutoringSessions",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AbsoluteUri",
                schema: "Generals",
                table: "Audits",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GradeRecoveryExams",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ClassroomId = table.Column<Guid>(nullable: false),
                    SectionId = table.Column<Guid>(nullable: false),
                    StartTime = table.Column<DateTime>(nullable: false),
                    EndTime = table.Column<DateTime>(nullable: false),
                    Status = table.Column<byte>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeRecoveryExams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GradeRecoveryExams_Classrooms_ClassroomId",
                        column: x => x.ClassroomId,
                        principalSchema: "Enrollment",
                        principalTable: "Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRecoveryExams_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubstituteExamDetails",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ClassroomId = table.Column<Guid>(nullable: false),
                    StartTime = table.Column<DateTime>(nullable: false),
                    EndTime = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubstituteExamDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubstituteExamDetails_Classrooms_ClassroomId",
                        column: x => x.ClassroomId,
                        principalSchema: "Enrollment",
                        principalTable: "Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GradeRecoveries",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ExamScore = table.Column<decimal>(nullable: true),
                    PrevFinalScore = table.Column<decimal>(nullable: true),
                    Absent = table.Column<bool>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false),
                    CourseTermId = table.Column<Guid>(nullable: false),
                    GradeId = table.Column<Guid>(nullable: true),
                    GradeRecoveryExamId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeRecoveries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GradeRecoveries_CourseTerms_CourseTermId",
                        column: x => x.CourseTermId,
                        principalSchema: "Enrollment",
                        principalTable: "CourseTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRecoveries_Grades_GradeId",
                        column: x => x.GradeId,
                        principalSchema: "Intranet",
                        principalTable: "Grades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRecoveries_GradeRecoveryExams_GradeRecoveryExamId",
                        column: x => x.GradeRecoveryExamId,
                        principalSchema: "Intranet",
                        principalTable: "GradeRecoveryExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRecoveries_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SubstituteExams_SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams",
                column: "SubstitueExamDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRecoveries_CourseTermId",
                schema: "Intranet",
                table: "GradeRecoveries",
                column: "CourseTermId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRecoveries_GradeId",
                schema: "Intranet",
                table: "GradeRecoveries",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRecoveries_GradeRecoveryExamId",
                schema: "Intranet",
                table: "GradeRecoveries",
                column: "GradeRecoveryExamId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRecoveries_StudentId",
                schema: "Intranet",
                table: "GradeRecoveries",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRecoveryExams_ClassroomId",
                schema: "Intranet",
                table: "GradeRecoveryExams",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRecoveryExams_SectionId",
                schema: "Intranet",
                table: "GradeRecoveryExams",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SubstituteExamDetails_ClassroomId",
                schema: "Intranet",
                table: "SubstituteExamDetails",
                column: "ClassroomId");

            migrationBuilder.AddForeignKey(
                name: "FK_SubstituteExams_SubstituteExamDetails_SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams",
                column: "SubstitueExamDetailId",
                principalSchema: "Intranet",
                principalTable: "SubstituteExamDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubstituteExams_SubstituteExamDetails_SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropTable(
                name: "GradeRecoveries",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "SubstituteExamDetails",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "GradeRecoveryExams",
                schema: "Intranet");

            migrationBuilder.DropIndex(
                name: "IX_SubstituteExams_SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropColumn(
                name: "UrlConference",
                schema: "Tutoring",
                table: "TutoringSessions");

            migrationBuilder.DropColumn(
                name: "SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropColumn(
                name: "AbsoluteUri",
                schema: "Generals",
                table: "Audits");
        }
    }
}
