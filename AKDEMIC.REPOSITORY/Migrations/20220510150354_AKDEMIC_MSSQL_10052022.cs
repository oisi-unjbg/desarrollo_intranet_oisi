using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_10052022 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CurrentDate",
                schema: "Intranet",
                table: "Campaigns");

            migrationBuilder.EnsureSchema(
                name: "Campus");

            migrationBuilder.AddColumn<string>(
                name: "ConcytecCode",
                schema: "Scale",
                table: "WorkerLaborInformation",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasConcytec",
                schema: "Scale",
                table: "WorkerLaborInformation",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasRenacyt",
                schema: "Scale",
                table: "WorkerLaborInformation",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "RenacytCode",
                schema: "Scale",
                table: "WorkerLaborInformation",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Year",
                schema: "Portal",
                table: "TransparencyResearchProjects",
                nullable: false,
                defaultValue: 2022);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "Portal",
                table: "TransparencyPortalInterestLinks",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<string>(
                name: "ExternalLink",
                schema: "Portal",
                table: "TransparencyCompetitions",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AverageSalary",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "BossEmail",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BossName",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BossPhoneNumber",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BossPosition",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DistrictId",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmploymentSituation",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "JobExchange",
                table: "EconomicActivities",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "JobExchange",
                table: "EconomicActivities",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "JobExchange",
                table: "EconomicActivities",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EconomicActivityDivisionId",
                schema: "JobExchange",
                table: "EconomicActivities",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "JobExchange",
                table: "EconomicActivities",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "JobExchange",
                table: "EconomicActivities",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SectorId",
                schema: "JobExchange",
                table: "Companies",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "JobExchange",
                table: "Companies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "JobExchange",
                table: "Companies",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFromSystem",
                schema: "JobExchange",
                table: "Companies",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "JobExchange",
                table: "Companies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "JobExchange",
                table: "Companies",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsValid",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "CourseTypeId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Investment",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Presentation",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateEvaluation",
                schema: "Admission",
                table: "AdmissionExams",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "FormationCourseTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationCourseTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GeneralLinks",
                schema: "Campus",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Link = table.Column<string>(nullable: true),
                    ImageUrl = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralLinks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EconomicActivitySections",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Code = table.Column<string>(maxLength: 50, nullable: true),
                    Name = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EconomicActivitySections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentGraduatedSurveys",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false),
                    TermId = table.Column<Guid>(nullable: false),
                    HasWorkingExperience = table.Column<bool>(nullable: false),
                    CurrentWork = table.Column<bool>(nullable: false),
                    EmploymentSituation = table.Column<int>(nullable: false),
                    CompanyId = table.Column<Guid>(nullable: true),
                    DistrictId = table.Column<Guid>(nullable: true),
                    Area = table.Column<string>(nullable: true),
                    Position = table.Column<string>(nullable: true),
                    MainFunctions = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: true),
                    EndDate = table.Column<DateTime>(nullable: true),
                    BossName = table.Column<string>(nullable: true),
                    BossPhoneNumber = table.Column<string>(nullable: true),
                    BossEmail = table.Column<string>(nullable: true),
                    BossPosition = table.Column<string>(nullable: true),
                    AverageSalary = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentGraduatedSurveys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentGraduatedSurveys_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "JobExchange",
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentGraduatedSurveys_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalSchema: "Generals",
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentGraduatedSurveys_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentGraduatedSurveys_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GeneralLinkRoles",
                schema: "Campus",
                columns: table => new
                {
                    ApplicationRoleId = table.Column<string>(nullable: false),
                    GeneralLinkId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralLinkRoles", x => new { x.GeneralLinkId, x.ApplicationRoleId });
                    table.ForeignKey(
                        name: "FK_GeneralLinkRoles_AspNetRoles_ApplicationRoleId",
                        column: x => x.ApplicationRoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GeneralLinkRoles_GeneralLinks_GeneralLinkId",
                        column: x => x.GeneralLinkId,
                        principalSchema: "Campus",
                        principalTable: "GeneralLinks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EconomicActivityDivisions",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Code = table.Column<string>(maxLength: 50, nullable: true),
                    Name = table.Column<string>(maxLength: 500, nullable: true),
                    EconomicActivitySectionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EconomicActivityDivisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EconomicActivityDivisions_EconomicActivitySections_EconomicActivitySectionId",
                        column: x => x.EconomicActivitySectionId,
                        principalSchema: "JobExchange",
                        principalTable: "EconomicActivitySections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentExperiences_DistrictId",
                schema: "JobExchange",
                table: "StudentExperiences",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_EconomicActivities_EconomicActivityDivisionId",
                schema: "JobExchange",
                table: "EconomicActivities",
                column: "EconomicActivityDivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationCourses_CourseTypeId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                column: "CourseTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GeneralLinkRoles_ApplicationRoleId",
                schema: "Campus",
                table: "GeneralLinkRoles",
                column: "ApplicationRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_EconomicActivityDivisions_EconomicActivitySectionId",
                schema: "JobExchange",
                table: "EconomicActivityDivisions",
                column: "EconomicActivitySectionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentGraduatedSurveys_CompanyId",
                schema: "JobExchange",
                table: "StudentGraduatedSurveys",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentGraduatedSurveys_DistrictId",
                schema: "JobExchange",
                table: "StudentGraduatedSurveys",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentGraduatedSurveys_StudentId",
                schema: "JobExchange",
                table: "StudentGraduatedSurveys",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentGraduatedSurveys_TermId",
                schema: "JobExchange",
                table: "StudentGraduatedSurveys",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_FormationCourses_FormationCourseTypes_CourseTypeId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                column: "CourseTypeId",
                principalTable: "FormationCourseTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EconomicActivities_EconomicActivityDivisions_EconomicActivityDivisionId",
                schema: "JobExchange",
                table: "EconomicActivities",
                column: "EconomicActivityDivisionId",
                principalSchema: "JobExchange",
                principalTable: "EconomicActivityDivisions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentExperiences_Districts_DistrictId",
                schema: "JobExchange",
                table: "StudentExperiences",
                column: "DistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FormationCourses_FormationCourseTypes_CourseTypeId",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_EconomicActivities_EconomicActivityDivisions_EconomicActivityDivisionId",
                schema: "JobExchange",
                table: "EconomicActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentExperiences_Districts_DistrictId",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropTable(
                name: "FormationCourseTypes");

            migrationBuilder.DropTable(
                name: "GeneralLinkRoles",
                schema: "Campus");

            migrationBuilder.DropTable(
                name: "EconomicActivityDivisions",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "StudentGraduatedSurveys",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "GeneralLinks",
                schema: "Campus");

            migrationBuilder.DropTable(
                name: "EconomicActivitySections",
                schema: "JobExchange");

            migrationBuilder.DropIndex(
                name: "IX_StudentExperiences_DistrictId",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropIndex(
                name: "IX_EconomicActivities_EconomicActivityDivisionId",
                schema: "JobExchange",
                table: "EconomicActivities");

            migrationBuilder.DropIndex(
                name: "IX_FormationCourses_CourseTypeId",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "ConcytecCode",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "HasConcytec",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "HasRenacyt",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "RenacytCode",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "Year",
                schema: "Portal",
                table: "TransparencyResearchProjects");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Portal",
                table: "TransparencyPortalInterestLinks");

            migrationBuilder.DropColumn(
                name: "ExternalLink",
                schema: "Portal",
                table: "TransparencyCompetitions");

            migrationBuilder.DropColumn(
                name: "AverageSalary",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "BossEmail",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "BossName",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "BossPhoneNumber",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "BossPosition",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "EmploymentSituation",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "JobExchange",
                table: "EconomicActivities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "JobExchange",
                table: "EconomicActivities");

            migrationBuilder.DropColumn(
                name: "EconomicActivityDivisionId",
                schema: "JobExchange",
                table: "EconomicActivities");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "JobExchange",
                table: "EconomicActivities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "JobExchange",
                table: "EconomicActivities");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "JobExchange",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "JobExchange",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IsFromSystem",
                schema: "JobExchange",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "JobExchange",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "JobExchange",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "IsValid",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses");

            migrationBuilder.DropColumn(
                name: "CourseTypeId",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "Investment",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "Presentation",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "JobExchange",
                table: "EconomicActivities",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SectorId",
                schema: "JobExchange",
                table: "Companies",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CurrentDate",
                schema: "Intranet",
                table: "Campaigns",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<DateTime>(
                name: "DateEvaluation",
                schema: "Admission",
                table: "AdmissionExams",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime));
        }
    }
}
