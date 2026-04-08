using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_23012022 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InternshipDevelopmentPlans_InternshipAspects_InternshipAspectId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments");

            migrationBuilder.DropForeignKey(
                name: "FK_InternshipDevelopmentPlans_InternshipValidationRequests_InternshipRequestId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InternshipDevelopmentPlans",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments");

            migrationBuilder.DropColumn(
                name: "File",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests");

            migrationBuilder.RenameTable(
                name: "InternshipRequests",
                schema: "WeeklyInternshipProgressDetails",
                newName: "WeeklyInternshipProgressDetails",
                newSchema: "PreprofesionalPractice");

            migrationBuilder.RenameTable(
                name: "InternshipRequests",
                schema: "WeeklyInternshipProgress",
                newName: "WeeklyInternshipProgress",
                newSchema: "PreprofesionalPractice");

            migrationBuilder.RenameIndex(
                name: "IX_InternshipDevelopmentPlans_InternshipRequestId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                newName: "IX_InternshipDevelopments_InternshipRequestId");

            migrationBuilder.AddColumn<string>(
                name: "Html",
                schema: "ResolutiveAct",
                table: "Documents",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "YNResponse",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                schema: "Library",
                table: "QuibukAuthorityTypes",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DateTime");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                schema: "Library",
                table: "QuibukAuthorityTypes",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DateTime");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                schema: "Library",
                table: "QuibukAuthorityFields",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DateTime");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                schema: "Library",
                table: "QuibukAuthorityFields",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DateTime");

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                schema: "Library",
                table: "QuibukAuthorities",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DateTime");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                schema: "Library",
                table: "QuibukAuthorities",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "DateTime");

            migrationBuilder.AddColumn<string>(
                name: "Image",
                schema: "Laurassia",
                table: "Alternatives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentFilePath",
                schema: "JobExchange",
                table: "StudentLanguages",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CertificateDate",
                schema: "JobExchange",
                table: "StudentCertificates",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CertificateFilePath",
                schema: "JobExchange",
                table: "StudentCertificates",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Level",
                schema: "JobExchange",
                table: "StudentCertificates",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Merit",
                schema: "JobExchange",
                table: "StudentCertificates",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "MeritFilePath",
                schema: "JobExchange",
                table: "StudentCertificates",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                schema: "JobExchange",
                table: "StudentCertificates",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DocumentFilePath",
                schema: "JobExchange",
                table: "StudentAbilities",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisabilityCertificatePath",
                schema: "JobExchange",
                table: "CurriculumVitaes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverLicenseCategory",
                schema: "JobExchange",
                table: "CurriculumVitaes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DriverLicenseCode",
                schema: "JobExchange",
                table: "CurriculumVitaes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TiutionNumber",
                schema: "JobExchange",
                table: "CurriculumVitaes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TiutionStatus",
                schema: "JobExchange",
                table: "CurriculumVitaes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CommisionInform",
                schema: "Intranet",
                table: "GradeReports",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CommisionInformDate",
                schema: "Intranet",
                table: "GradeReports",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DegreeTitleCommision",
                schema: "Intranet",
                table: "GradeReports",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GraduatedCertificatePath",
                schema: "Intranet",
                table: "GradeReports",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GraduatedResolution",
                schema: "Intranet",
                table: "GradeReports",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GraduatedResolutionDate",
                schema: "Intranet",
                table: "GradeReports",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GraduatedResolutionPath",
                schema: "Intranet",
                table: "GradeReports",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Generals",
                table: "ExternalUsers",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "PaymentToValidates",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "System",
                schema: "DocumentaryProcedure",
                table: "DocumentTemplates",
                nullable: false,
                defaultValue: (byte)4);

            migrationBuilder.AddColumn<bool>(
                name: "EnabledResolutiveActs",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LegalSecretaryId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolutiveActsDirectorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationSector",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DegreeGradeFilePath",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvestigationLine",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RecordSustentationFilePath",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolutionByFacultyCouncilPath",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolutionByUniversityCouncilPath",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResolutionDateByFacultyCouncil",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolutionNumberByFacultyCouncil",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TransactionConceptId",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TransactionFee",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsForGraduatedStudents",
                schema: "Admission",
                table: "AdmissionTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_InternshipDevelopments",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                columns: new[] { "InternshipAspectId", "InternshipRequestId" });

            migrationBuilder.CreateTable(
                name: "ProcedureFolders",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Code = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    DependencyId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcedureFolders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcedureFolders_Dependencies_DependencyId",
                        column: x => x.DependencyId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "Dependencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentComplementaryStudies",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Institution = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: true),
                    Type = table.Column<int>(nullable: false),
                    TotalHours = table.Column<int>(nullable: false),
                    CertificateFilePath = table.Column<string>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentComplementaryStudies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentComplementaryStudies_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentSpecialityCertificates",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Institution = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: true),
                    HasExpirationDate = table.Column<bool>(nullable: false),
                    SpecialityCertificateFilePath = table.Column<string>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentSpecialityCertificates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentSpecialityCertificates_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransparencyPortalInterestLinks",
                schema: "Portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Icon = table.Column<string>(nullable: true),
                    Text = table.Column<string>(nullable: true),
                    Url = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransparencyPortalInterestLinks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InternshipRequestFiles",
                schema: "PreprofesionalPractice",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false),
                    InternshipRequestId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipRequestFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternshipRequestFiles_InternshipValidationRequests_InternshipRequestId",
                        column: x => x.InternshipRequestId,
                        principalSchema: "PreprofesionalPractice",
                        principalTable: "InternshipRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExternalUsers_UserId",
                schema: "Generals",
                table: "ExternalUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentToValidates_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "PaymentToValidates",
                column: "EntityLoadFormatId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "EntityLoadFormatId");

            migrationBuilder.CreateIndex(
                name: "IX_BankTemporalPayments_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "EntityLoadFormatId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProcedures_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                column: "ProcedureFolderId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                column: "ProcedureFolderId");

            migrationBuilder.CreateIndex(
                name: "IX_Dependencies_LegalSecretaryId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "LegalSecretaryId");

            migrationBuilder.CreateIndex(
                name: "IX_Dependencies_ResolutiveActsDirectorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "ResolutiveActsDirectorId");

            migrationBuilder.CreateIndex(
                name: "IX_EntityLoadFormats_TransactionConceptId",
                schema: "Admission",
                table: "EntityLoadFormats",
                column: "TransactionConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcedureFolders_DependencyId",
                schema: "DocumentaryProcedure",
                table: "ProcedureFolders",
                column: "DependencyId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentComplementaryStudies_StudentId",
                schema: "JobExchange",
                table: "StudentComplementaryStudies",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSpecialityCertificates_StudentId",
                schema: "JobExchange",
                table: "StudentSpecialityCertificates",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipRequestFiles_InternshipRequestId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequestFiles",
                column: "InternshipRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_EntityLoadFormats_Concepts_TransactionConceptId",
                schema: "Admission",
                table: "EntityLoadFormats",
                column: "TransactionConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencies_AspNetUsers_LegalSecretaryId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "LegalSecretaryId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencies_AspNetUsers_ResolutiveActsDirectorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "ResolutiveActsDirectorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Procedures_ProcedureFolders_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                column: "ProcedureFolderId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "ProcedureFolders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProcedures_ProcedureFolders_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                column: "ProcedureFolderId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "ProcedureFolders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BankTemporalPayments_EntityLoadFormats_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "EntityLoadFormatId",
                principalSchema: "Admission",
                principalTable: "EntityLoadFormats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_EntityLoadFormats_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "EntityLoadFormatId",
                principalSchema: "Admission",
                principalTable: "EntityLoadFormats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentToValidates_EntityLoadFormats_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "PaymentToValidates",
                column: "EntityLoadFormatId",
                principalSchema: "Admission",
                principalTable: "EntityLoadFormats",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalUsers_AspNetUsers_UserId",
                schema: "Generals",
                table: "ExternalUsers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InternshipDevelopments_InternshipAspects_InternshipAspectId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                column: "InternshipAspectId",
                principalSchema: "PreprofesionalPractice",
                principalTable: "InternshipAspects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InternshipDevelopments_InternshipValidationRequests_InternshipRequestId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                column: "InternshipRequestId",
                principalSchema: "PreprofesionalPractice",
                principalTable: "InternshipRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EntityLoadFormats_Concepts_TransactionConceptId",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropForeignKey(
                name: "FK_Dependencies_AspNetUsers_LegalSecretaryId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropForeignKey(
                name: "FK_Dependencies_AspNetUsers_ResolutiveActsDirectorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropForeignKey(
                name: "FK_Procedures_ProcedureFolders_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProcedures_ProcedureFolders_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropForeignKey(
                name: "FK_BankTemporalPayments_EntityLoadFormats_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_EntityLoadFormats_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_PaymentToValidates_EntityLoadFormats_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "PaymentToValidates");

            migrationBuilder.DropForeignKey(
                name: "FK_ExternalUsers_AspNetUsers_UserId",
                schema: "Generals",
                table: "ExternalUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_InternshipDevelopments_InternshipAspects_InternshipAspectId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments");

            migrationBuilder.DropForeignKey(
                name: "FK_InternshipDevelopments_InternshipValidationRequests_InternshipRequestId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments");

            migrationBuilder.DropTable(
                name: "ProcedureFolders",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropTable(
                name: "StudentComplementaryStudies",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "StudentSpecialityCertificates",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "TransparencyPortalInterestLinks",
                schema: "Portal");

            migrationBuilder.DropTable(
                name: "InternshipRequestFiles",
                schema: "PreprofesionalPractice");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InternshipDevelopments",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments");

            migrationBuilder.DropIndex(
                name: "IX_ExternalUsers_UserId",
                schema: "Generals",
                table: "ExternalUsers");

            migrationBuilder.DropIndex(
                name: "IX_PaymentToValidates_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "PaymentToValidates");

            migrationBuilder.DropIndex(
                name: "IX_Payments_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_BankTemporalPayments_EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropIndex(
                name: "IX_UserProcedures_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropIndex(
                name: "IX_Procedures_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropIndex(
                name: "IX_Dependencies_LegalSecretaryId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropIndex(
                name: "IX_Dependencies_ResolutiveActsDirectorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropIndex(
                name: "IX_EntityLoadFormats_TransactionConceptId",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "Html",
                schema: "ResolutiveAct",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "YNResponse",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments");

            migrationBuilder.DropColumn(
                name: "Image",
                schema: "Laurassia",
                table: "Alternatives");

            migrationBuilder.DropColumn(
                name: "DocumentFilePath",
                schema: "JobExchange",
                table: "StudentLanguages");

            migrationBuilder.DropColumn(
                name: "CertificateDate",
                schema: "JobExchange",
                table: "StudentCertificates");

            migrationBuilder.DropColumn(
                name: "CertificateFilePath",
                schema: "JobExchange",
                table: "StudentCertificates");

            migrationBuilder.DropColumn(
                name: "Level",
                schema: "JobExchange",
                table: "StudentCertificates");

            migrationBuilder.DropColumn(
                name: "Merit",
                schema: "JobExchange",
                table: "StudentCertificates");

            migrationBuilder.DropColumn(
                name: "MeritFilePath",
                schema: "JobExchange",
                table: "StudentCertificates");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "JobExchange",
                table: "StudentCertificates");

            migrationBuilder.DropColumn(
                name: "DocumentFilePath",
                schema: "JobExchange",
                table: "StudentAbilities");

            migrationBuilder.DropColumn(
                name: "DisabilityCertificatePath",
                schema: "JobExchange",
                table: "CurriculumVitaes");

            migrationBuilder.DropColumn(
                name: "DriverLicenseCategory",
                schema: "JobExchange",
                table: "CurriculumVitaes");

            migrationBuilder.DropColumn(
                name: "DriverLicenseCode",
                schema: "JobExchange",
                table: "CurriculumVitaes");

            migrationBuilder.DropColumn(
                name: "TiutionNumber",
                schema: "JobExchange",
                table: "CurriculumVitaes");

            migrationBuilder.DropColumn(
                name: "TiutionStatus",
                schema: "JobExchange",
                table: "CurriculumVitaes");

            migrationBuilder.DropColumn(
                name: "CommisionInform",
                schema: "Intranet",
                table: "GradeReports");

            migrationBuilder.DropColumn(
                name: "CommisionInformDate",
                schema: "Intranet",
                table: "GradeReports");

            migrationBuilder.DropColumn(
                name: "DegreeTitleCommision",
                schema: "Intranet",
                table: "GradeReports");

            migrationBuilder.DropColumn(
                name: "GraduatedCertificatePath",
                schema: "Intranet",
                table: "GradeReports");

            migrationBuilder.DropColumn(
                name: "GraduatedResolution",
                schema: "Intranet",
                table: "GradeReports");

            migrationBuilder.DropColumn(
                name: "GraduatedResolutionDate",
                schema: "Intranet",
                table: "GradeReports");

            migrationBuilder.DropColumn(
                name: "GraduatedResolutionPath",
                schema: "Intranet",
                table: "GradeReports");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Generals",
                table: "ExternalUsers");

            migrationBuilder.DropColumn(
                name: "EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "PaymentToValidates");

            migrationBuilder.DropColumn(
                name: "EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "EntityLoadFormatId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropColumn(
                name: "ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "System",
                schema: "DocumentaryProcedure",
                table: "DocumentTemplates");

            migrationBuilder.DropColumn(
                name: "EnabledResolutiveActs",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "LegalSecretaryId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "ResolutiveActsDirectorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "ApplicationSector",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "DegreeGradeFilePath",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "InvestigationLine",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "RecordSustentationFilePath",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "ResolutionByFacultyCouncilPath",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "ResolutionByUniversityCouncilPath",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "ResolutionDateByFacultyCouncil",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "ResolutionNumberByFacultyCouncil",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.DropColumn(
                name: "TransactionConceptId",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "TransactionFee",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "IsForGraduatedStudents",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.EnsureSchema(
                name: "WeeklyInternshipProgress");

            migrationBuilder.EnsureSchema(
                name: "WeeklyInternshipProgressDetails");

            migrationBuilder.RenameTable(
                name: "WeeklyInternshipProgressDetails",
                schema: "PreprofesionalPractice",
                newName: "InternshipRequests",
                newSchema: "WeeklyInternshipProgressDetails");

            migrationBuilder.RenameTable(
                name: "WeeklyInternshipProgress",
                schema: "PreprofesionalPractice",
                newName: "InternshipRequests",
                newSchema: "WeeklyInternshipProgress");

            migrationBuilder.RenameIndex(
                name: "IX_InternshipDevelopments_InternshipRequestId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                newName: "IX_InternshipDevelopmentPlans_InternshipRequestId");

            migrationBuilder.AddColumn<string>(
                name: "File",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                schema: "Library",
                table: "QuibukAuthorityTypes",
                type: "DateTime",
                nullable: false,
                oldClrType: typeof(DateTime));

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                schema: "Library",
                table: "QuibukAuthorityTypes",
                type: "DateTime",
                nullable: false,
                oldClrType: typeof(DateTime));

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                schema: "Library",
                table: "QuibukAuthorityFields",
                type: "DateTime",
                nullable: false,
                oldClrType: typeof(DateTime));

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                schema: "Library",
                table: "QuibukAuthorityFields",
                type: "DateTime",
                nullable: false,
                oldClrType: typeof(DateTime));

            migrationBuilder.AlterColumn<DateTime>(
                name: "updated_at",
                schema: "Library",
                table: "QuibukAuthorities",
                type: "DateTime",
                nullable: false,
                oldClrType: typeof(DateTime));

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                schema: "Library",
                table: "QuibukAuthorities",
                type: "DateTime",
                nullable: false,
                oldClrType: typeof(DateTime));

            migrationBuilder.AddPrimaryKey(
                name: "PK_InternshipDevelopmentPlans",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                columns: new[] { "InternshipAspectId", "InternshipRequestId" });

            migrationBuilder.AddForeignKey(
                name: "FK_InternshipDevelopmentPlans_InternshipAspects_InternshipAspectId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                column: "InternshipAspectId",
                principalSchema: "PreprofesionalPractice",
                principalTable: "InternshipAspects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InternshipDevelopmentPlans_InternshipValidationRequests_InternshipRequestId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                column: "InternshipRequestId",
                principalSchema: "PreprofesionalPractice",
                principalTable: "InternshipRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
