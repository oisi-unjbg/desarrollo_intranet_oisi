using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_16042021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyResearchProjects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyResearchProjects",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyResearchProjects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyResearchProjects",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyPublicInformation",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyPublicInformation",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyPublicInformation",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyPublicInformation",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyPortalRegulations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyPortalRegulations",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyPortalRegulations",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyPortalRegulations",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "SessionRecords",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "SessionRecords",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "SessionRecords",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "SessionRecords",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "InstitutionalActivityFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "InstitutionalActivityFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "InstitutionalActivityFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "InstitutionalActivityFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "InstitutionalActivities",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "InstitutionalActivities",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "InstitutionalActivities",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "InstitutionalActivities",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "FinancialStatements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "FinancialStatements",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "FinancialStatements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "FinancialStatements",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "FinancialStatementFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "FinancialStatementFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "FinancialStatementFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "FinancialStatementFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExtraCredits",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ExtraScore",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Activities",
                schema: "Evaluation",
                table: "CulturalActivities",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CareerId",
                schema: "Evaluation",
                table: "CulturalActivities",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Competencies",
                schema: "Evaluation",
                table: "CulturalActivities",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrivate",
                schema: "Evaluation",
                table: "CulturalActivities",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Objective",
                schema: "Evaluation",
                table: "CulturalActivities",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Strategy",
                schema: "Evaluation",
                table: "CulturalActivities",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Users",
                schema: "Evaluation",
                table: "CulturalActivities",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "EnrollmentTurns",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "EnrollmentTurns",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "EnrollmentTurns",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "EnrollmentTurns",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "TransparencyManagementDocuments",
                schema: "Portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Url = table.Column<string>(nullable: true),
                    IsLink = table.Column<bool>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransparencyManagementDocuments", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CulturalActivities_CareerId",
                schema: "Evaluation",
                table: "CulturalActivities",
                column: "CareerId");

            migrationBuilder.AddForeignKey(
                name: "FK_CulturalActivities_Careers_CareerId",
                schema: "Evaluation",
                table: "CulturalActivities",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CulturalActivities_Careers_CareerId",
                schema: "Evaluation",
                table: "CulturalActivities");

            migrationBuilder.DropTable(
                name: "TransparencyManagementDocuments",
                schema: "Portal");

            migrationBuilder.DropIndex(
                name: "IX_CulturalActivities_CareerId",
                schema: "Evaluation",
                table: "CulturalActivities");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyResearchProjects");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyResearchProjects");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyResearchProjects");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyResearchProjects");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyPublicInformation");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyPublicInformation");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyPublicInformation");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyPublicInformation");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "TransparencyPortalRegulations");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "TransparencyPortalRegulations");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "TransparencyPortalRegulations");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "TransparencyPortalRegulations");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "SessionRecords");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "SessionRecords");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "SessionRecords");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "SessionRecords");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "InstitutionalActivityFiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "InstitutionalActivityFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "InstitutionalActivityFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "InstitutionalActivityFiles");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "InstitutionalActivities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "InstitutionalActivities");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "InstitutionalActivities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "InstitutionalActivities");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "FinancialStatements");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "FinancialStatements");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "FinancialStatements");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "FinancialStatements");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "FinancialStatementFiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "FinancialStatementFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "FinancialStatementFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "FinancialStatementFiles");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "ExtraCredits",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "ExtraScore",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "Activities",
                schema: "Evaluation",
                table: "CulturalActivities");

            migrationBuilder.DropColumn(
                name: "CareerId",
                schema: "Evaluation",
                table: "CulturalActivities");

            migrationBuilder.DropColumn(
                name: "Competencies",
                schema: "Evaluation",
                table: "CulturalActivities");

            migrationBuilder.DropColumn(
                name: "IsPrivate",
                schema: "Evaluation",
                table: "CulturalActivities");

            migrationBuilder.DropColumn(
                name: "Objective",
                schema: "Evaluation",
                table: "CulturalActivities");

            migrationBuilder.DropColumn(
                name: "Strategy",
                schema: "Evaluation",
                table: "CulturalActivities");

            migrationBuilder.DropColumn(
                name: "Users",
                schema: "Evaluation",
                table: "CulturalActivities");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "EnrollmentTurns");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "EnrollmentTurns");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "EnrollmentTurns");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "EnrollmentTurns");
        }
    }
}
