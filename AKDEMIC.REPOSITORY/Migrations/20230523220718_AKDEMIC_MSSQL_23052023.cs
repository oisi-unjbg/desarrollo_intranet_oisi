using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_23052023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FormationRegisterCourses",
                schema: "ContinuingEducation");

            migrationBuilder.AddColumn<Guid>(
                name: "CafeteriaPostulationId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Topic",
                schema: "Tutoring",
                table: "TutoringSessions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdministrativeAssistantId",
                schema: "Enrollment",
                table: "Faculties",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Ubigeo",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CareerId",
                schema: "AcademicExchange",
                table: "AcademicAgreements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FacultyId",
                schema: "AcademicExchange",
                table: "AcademicAgreements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AeContactMessages",
                schema: "AcademicExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AeContactMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AeContactMessages_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CafeteriaPostulations",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CafeteriaServiceTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaPostulations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafeteriaPostulations_CafeteriaServiceTerms_CafeteriaServiceTermId",
                        column: x => x.CafeteriaServiceTermId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaServiceTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CafeteriaPostulations_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FormationRegisterSections",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaternalSurname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaternalSurname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Dni = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cellphone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInternal = table.Column<bool>(type: "bit", nullable: false),
                    IsValid = table.Column<bool>(type: "bit", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Age = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudyLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationRegisterSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormationRegisterSections_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FormationRegisterSections_FormationSections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "ContinuingEducation",
                        principalTable: "FormationSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TutorWorkingPlans",
                schema: "Tutoring",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkingPlanPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TutorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TutorWorkingPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TutorWorkingPlans_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TutorWorkingPlans_Tutors_TutorId",
                        column: x => x.TutorId,
                        principalSchema: "Tutoring",
                        principalTable: "Tutors",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserCafeteriaServiceTerms_CafeteriaPostulationId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms",
                column: "CafeteriaPostulationId");

            migrationBuilder.CreateIndex(
                name: "IX_Scholarships_FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_Faculties_AdministrativeAssistantId",
                schema: "Enrollment",
                table: "Faculties",
                column: "AdministrativeAssistantId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicAgreements_CareerId",
                schema: "AcademicExchange",
                table: "AcademicAgreements",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicAgreements_FacultyId",
                schema: "AcademicExchange",
                table: "AcademicAgreements",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_AeContactMessages_UserId",
                schema: "AcademicExchange",
                table: "AeContactMessages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaPostulations_CafeteriaServiceTermId",
                schema: "Cafeteria",
                table: "CafeteriaPostulations",
                column: "CafeteriaServiceTermId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaPostulations_StudentId",
                schema: "Cafeteria",
                table: "CafeteriaPostulations",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationRegisterSections_SectionId",
                schema: "ContinuingEducation",
                table: "FormationRegisterSections",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationRegisterSections_UserId",
                schema: "ContinuingEducation",
                table: "FormationRegisterSections",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TutorWorkingPlans_TermId",
                schema: "Tutoring",
                table: "TutorWorkingPlans",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_TutorWorkingPlans_TutorId",
                schema: "Tutoring",
                table: "TutorWorkingPlans",
                column: "TutorId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicAgreements_Careers_CareerId",
                schema: "AcademicExchange",
                table: "AcademicAgreements",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicAgreements_Faculties_FacultyId",
                schema: "AcademicExchange",
                table: "AcademicAgreements",
                column: "FacultyId",
                principalSchema: "Enrollment",
                principalTable: "Faculties",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Faculties_AspNetUsers_AdministrativeAssistantId",
                schema: "Enrollment",
                table: "Faculties",
                column: "AdministrativeAssistantId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Scholarships_Faculties_FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships",
                column: "FacultyId",
                principalSchema: "Enrollment",
                principalTable: "Faculties",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserCafeteriaServiceTerms_CafeteriaPostulations_CafeteriaPostulationId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms",
                column: "CafeteriaPostulationId",
                principalSchema: "Cafeteria",
                principalTable: "CafeteriaPostulations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicAgreements_Careers_CareerId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicAgreements_Faculties_FacultyId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.DropForeignKey(
                name: "FK_Faculties_AspNetUsers_AdministrativeAssistantId",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropForeignKey(
                name: "FK_Scholarships_Faculties_FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships");

            migrationBuilder.DropForeignKey(
                name: "FK_UserCafeteriaServiceTerms_CafeteriaPostulations_CafeteriaPostulationId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms");

            migrationBuilder.DropTable(
                name: "AeContactMessages",
                schema: "AcademicExchange");

            migrationBuilder.DropTable(
                name: "CafeteriaPostulations",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "FormationRegisterSections",
                schema: "ContinuingEducation");

            migrationBuilder.DropTable(
                name: "TutorWorkingPlans",
                schema: "Tutoring");

            migrationBuilder.DropIndex(
                name: "IX_UserCafeteriaServiceTerms_CafeteriaPostulationId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms");

            migrationBuilder.DropIndex(
                name: "IX_Scholarships_FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships");

            migrationBuilder.DropIndex(
                name: "IX_Faculties_AdministrativeAssistantId",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropIndex(
                name: "IX_AcademicAgreements_CareerId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.DropIndex(
                name: "IX_AcademicAgreements_FacultyId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.DropColumn(
                name: "CafeteriaPostulationId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms");

            migrationBuilder.DropColumn(
                name: "Topic",
                schema: "Tutoring",
                table: "TutoringSessions");

            migrationBuilder.DropColumn(
                name: "FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships");

            migrationBuilder.DropColumn(
                name: "AdministrativeAssistantId",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "Ubigeo",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CareerId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.DropColumn(
                name: "FacultyId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.CreateTable(
                name: "FormationRegisterCourses",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Age = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cellphone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Dni = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInternal = table.Column<bool>(type: "bit", nullable: false),
                    IsValid = table.Column<bool>(type: "bit", nullable: false),
                    MaternalSurname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaternalSurname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudyLevel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationRegisterCourses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormationRegisterCourses_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FormationRegisterCourses_FormationCourses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "ContinuingEducation",
                        principalTable: "FormationCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FormationRegisterCourses_CourseId",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationRegisterCourses_UserId",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses",
                column: "UserId");
        }
    }
}
