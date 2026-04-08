using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_15052020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeacherCoordinator",
                schema: "TeachingManagement");

            migrationBuilder.AddColumn<decimal>(
                name: "Percentage",
                schema: "Laurassia",
                table: "Alternatives",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Features",
                schema: "Enrollment",
                table: "CourseSyllabus",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LearningEnvironment",
                schema: "Enrollment",
                table: "CourseSyllabus",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeacherCondition",
                schema: "Enrollment",
                table: "CourseSyllabus",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeacherName",
                schema: "Enrollment",
                table: "CourseSyllabus",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeacherSpeciality",
                schema: "Enrollment",
                table: "CourseSyllabus",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FrequentQuestionLinks",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Url = table.Column<string>(nullable: true),
                    FrequentQuestionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FrequentQuestionLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FrequentQuestionLinks_FrequentQuestions_FrequentQuestionId",
                        column: x => x.FrequentQuestionId,
                        principalSchema: "Laurassia",
                        principalTable: "FrequentQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EmailManagements",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Email = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true),
                    System = table.Column<int>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailManagements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SectionsDuplicateContents",
                schema: "Intranet",
                columns: table => new
                {
                    SectionAId = table.Column<Guid>(nullable: false),
                    SectionBId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionsDuplicateContents", x => new { x.SectionAId, x.SectionBId });
                    table.ForeignKey(
                        name: "FK_SectionsDuplicateContents_Sections_SectionAId",
                        column: x => x.SectionAId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SectionsDuplicateContents_Sections_SectionBId",
                        column: x => x.SectionBId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FrequentQuestionLinks_FrequentQuestionId",
                table: "FrequentQuestionLinks",
                column: "FrequentQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_SectionsDuplicateContents_SectionBId",
                schema: "Intranet",
                table: "SectionsDuplicateContents",
                column: "SectionBId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FrequentQuestionLinks");

            migrationBuilder.DropTable(
                name: "EmailManagements",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "SectionsDuplicateContents",
                schema: "Intranet");

            migrationBuilder.DropColumn(
                name: "Percentage",
                schema: "Laurassia",
                table: "Alternatives");

            migrationBuilder.DropColumn(
                name: "Features",
                schema: "Enrollment",
                table: "CourseSyllabus");

            migrationBuilder.DropColumn(
                name: "LearningEnvironment",
                schema: "Enrollment",
                table: "CourseSyllabus");

            migrationBuilder.DropColumn(
                name: "TeacherCondition",
                schema: "Enrollment",
                table: "CourseSyllabus");

            migrationBuilder.DropColumn(
                name: "TeacherName",
                schema: "Enrollment",
                table: "CourseSyllabus");

            migrationBuilder.DropColumn(
                name: "TeacherSpeciality",
                schema: "Enrollment",
                table: "CourseSyllabus");

            migrationBuilder.CreateTable(
                name: "TeacherCoordinator",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherCoordinator", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherCoordinator_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "Enrollment",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherCoordinator_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCoordinator_CourseId",
                schema: "TeachingManagement",
                table: "TeacherCoordinator",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCoordinator_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherCoordinator",
                column: "TeacherId");
        }
    }
}
