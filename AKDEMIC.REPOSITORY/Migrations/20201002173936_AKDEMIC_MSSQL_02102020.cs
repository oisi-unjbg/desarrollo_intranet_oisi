using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_02102020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GeneralSkills",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.DropColumn(
                name: "SpecificSkills",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndTime",
                schema: "Tutoring",
                table: "TutoringAnnouncements",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CompetencieId",
                schema: "Enrollment",
                table: "AcademicYearCourses",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalUserId",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Competencies",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Competencies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CurriculumCompetencies",
                schema: "Enrollment",
                columns: table => new
                {
                    CompetencieId = table.Column<Guid>(nullable: false),
                    CurriculumId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurriculumCompetencies", x => new { x.CurriculumId, x.CompetencieId });
                    table.ForeignKey(
                        name: "FK_CurriculumCompetencies_Competencies_CompetencieId",
                        column: x => x.CompetencieId,
                        principalSchema: "Enrollment",
                        principalTable: "Competencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CurriculumCompetencies_Curriculums_CurriculumId",
                        column: x => x.CurriculumId,
                        principalSchema: "Enrollment",
                        principalTable: "Curriculums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicYearCourses_CompetencieId",
                schema: "Enrollment",
                table: "AcademicYearCourses",
                column: "CompetencieId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ExternalUserId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "ExternalUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CurriculumCompetencies_CompetencieId",
                schema: "Enrollment",
                table: "CurriculumCompetencies",
                column: "CompetencieId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_ExternalUsers_ExternalUserId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "ExternalUserId",
                principalSchema: "Generals",
                principalTable: "ExternalUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicYearCourses_Competencies_CompetencieId",
                schema: "Enrollment",
                table: "AcademicYearCourses",
                column: "CompetencieId",
                principalSchema: "Enrollment",
                principalTable: "Competencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_ExternalUsers_ExternalUserId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicYearCourses_Competencies_CompetencieId",
                schema: "Enrollment",
                table: "AcademicYearCourses");

            migrationBuilder.DropTable(
                name: "CurriculumCompetencies",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "Competencies",
                schema: "Enrollment");

            migrationBuilder.DropIndex(
                name: "IX_AcademicYearCourses_CompetencieId",
                schema: "Enrollment",
                table: "AcademicYearCourses");

            migrationBuilder.DropIndex(
                name: "IX_Payments_ExternalUserId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "EndTime",
                schema: "Tutoring",
                table: "TutoringAnnouncements");

            migrationBuilder.DropColumn(
                name: "CompetencieId",
                schema: "Enrollment",
                table: "AcademicYearCourses");

            migrationBuilder.DropColumn(
                name: "ExternalUserId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.AddColumn<string>(
                name: "GeneralSkills",
                schema: "Enrollment",
                table: "Curriculums",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SpecificSkills",
                schema: "Enrollment",
                table: "Curriculums",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
