using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_13082021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HistoricalReferredAppointments_Doctors_DoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropForeignKey(
                name: "FK_HistoricalReferredAppointments_AspNetUsers_UserId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAppointments_Doctors_DoctorId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAppointments_AspNetUsers_UserId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicConsults_Doctors_DoctorId",
                schema: "Intranet",
                table: "TopicConsults");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_Terms_TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropTable(
                name: "Doctors",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "DoctorSpecialties",
                schema: "Intranet");

            migrationBuilder.DropIndex(
                name: "IX_TutorTutoringStudents_TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropIndex(
                name: "IX_MedicalAppointments_UserId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropIndex(
                name: "IX_HistoricalReferredAppointments_DoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropIndex(
                name: "IX_HistoricalReferredAppointments_UserId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropColumn(
                name: "CreateAt",
                schema: "EconomicManagement",
                table: "CatalogItems");

            migrationBuilder.RenameTable(
                name: "VirtualClasses",
                schema: "Laurassia",
                newName: "VirtualClass",
                newSchema: "Laurassia");

            migrationBuilder.AddColumn<bool>(
                name: "EnabledCriterions",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationTemplates",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "PerformanceEvaluationCriterionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DoctorId",
                schema: "Intranet",
                table: "TopicConsults",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Intranet",
                table: "StudentObservations",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DoctorId",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "AbsenceJustificationReason",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "AbsenceJustificationStatus",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferredByDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferredToDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeanResolution",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeanResolutionFile",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RacialIdentity",
                schema: "Generals",
                table: "Students",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "DeanResolution",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeanResolutionFile",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UniversityAssemblyResolution",
                schema: "Enrollment",
                table: "Curriculums",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UniversityAssemblyResolutionDate",
                schema: "Enrollment",
                table: "Curriculums",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UniversityAssemblyResolutionFile",
                schema: "Enrollment",
                table: "Curriculums",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "CoursesRecognition",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "CoursesRecognition",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "Enrollment",
                table: "CoursesRecognition",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "Enrollment",
                table: "CoursesRecognition",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "CoursesRecognition",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "CoursesRecognition",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "CourseEquivalences",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "CourseEquivalences",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "CourseEquivalences",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "CourseEquivalences",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UITId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExamCampusId",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RacialIdentity",
                schema: "Admission",
                table: "Postulants",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateTable(
                name: "ApplicationTermCampuses",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RelationId = table.Column<string>(maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ApplicationTermId = table.Column<Guid>(nullable: false),
                    CampusId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationTermCampuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationTermCampuses_ApplicationTerms_ApplicationTermId",
                        column: x => x.ApplicationTermId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationTermCampuses_Campuses_CampusId",
                        column: x => x.CampusId,
                        principalSchema: "Enrollment",
                        principalTable: "Campuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SanctionedPostulants",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    DNI = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    PaternalSurname = table.Column<string>(nullable: true),
                    MaternalSurname = table.Column<string>(nullable: true),
                    FullName = table.Column<string>(nullable: true),
                    Reason = table.Column<string>(nullable: true),
                    ApplicationTermId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanctionedPostulants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SanctionedPostulants_ApplicationTerms_ApplicationTermId",
                        column: x => x.ApplicationTermId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SignedDocuments",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    FileName = table.Column<string>(nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    Html = table.Column<string>(nullable: true),
                    IsSigned = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SignedDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SignedDocuments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Heritages",
                schema: "EconomicManagement",
                columns: table => new
                {
                    DependencyId = table.Column<Guid>(nullable: false),
                    CatalogItemId = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Quantity = table.Column<int>(nullable: false),
                    Code = table.Column<string>(nullable: true),
                    Ubication = table.Column<string>(nullable: true),
                    PecosaCode = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Heritages", x => new { x.DependencyId, x.CatalogItemId });
                    table.ForeignKey(
                        name: "FK_Heritages_CatalogItems_CatalogItemId",
                        column: x => x.CatalogItemId,
                        principalSchema: "EconomicManagement",
                        principalTable: "CatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Heritages_Dependencies_DependencyId",
                        column: x => x.DependencyId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "Dependencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InternalOutputs",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    DependencyId = table.Column<Guid>(nullable: false),
                    ToUserId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternalOutputs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternalOutputs_Dependencies_DependencyId",
                        column: x => x.DependencyId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "Dependencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InternalOutputs_AspNetUsers_ToUserId",
                        column: x => x.ToUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CurriculumEquivalences",
                schema: "Enrollment",
                columns: table => new
                {
                    NewCurriculumId = table.Column<Guid>(nullable: false),
                    OldCurriculumId = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CurriculumEquivalences", x => new { x.NewCurriculumId, x.OldCurriculumId });
                    table.ForeignKey(
                        name: "FK_CurriculumEquivalences_Curriculums_NewCurriculumId",
                        column: x => x.NewCurriculumId,
                        principalSchema: "Enrollment",
                        principalTable: "Curriculums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CurriculumEquivalences_Curriculums_OldCurriculumId",
                        column: x => x.OldCurriculumId,
                        principalSchema: "Enrollment",
                        principalTable: "Curriculums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstitutionalWelfareScholarshipTypes",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstitutionalWelfareScholarshipTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PerformanceEvaluationCriterions",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    PerformanceEvaluationTemplateId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerformanceEvaluationCriterions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PerformanceEvaluationCriterions_PerformanceEvaluationTemplates_PerformanceEvaluationTemplateId",
                        column: x => x.PerformanceEvaluationTemplateId,
                        principalSchema: "TeachingManagement",
                        principalTable: "PerformanceEvaluationTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InternalOutputItems",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Quantity = table.Column<int>(nullable: false),
                    CatalogItemId = table.Column<Guid>(nullable: false),
                    InternalOutputId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternalOutputItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternalOutputItems_CatalogItems_CatalogItemId",
                        column: x => x.CatalogItemId,
                        principalSchema: "EconomicManagement",
                        principalTable: "CatalogItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InternalOutputItems_InternalOutputs_InternalOutputId",
                        column: x => x.InternalOutputId,
                        principalSchema: "EconomicManagement",
                        principalTable: "InternalOutputs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstitutionalWelfareScholarships",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    ApplicationStartDate = table.Column<DateTime>(nullable: false),
                    ApplicationEndDate = table.Column<DateTime>(nullable: false),
                    InstitutionalWelfareScholarshipTypeId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstitutionalWelfareScholarships", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstitutionalWelfareScholarships_InstitutionalWelfareScholarshipTypes_InstitutionalWelfareScholarshipTypeId",
                        column: x => x.InstitutionalWelfareScholarshipTypeId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "InstitutionalWelfareScholarshipTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstitutionalWelfareScholarshipFormats",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    InstitutionalWelfareScholarshipId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstitutionalWelfareScholarshipFormats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstitutionalWelfareScholarshipFormats_InstitutionalWelfareScholarships_InstitutionalWelfareScholarshipId",
                        column: x => x.InstitutionalWelfareScholarshipId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "InstitutionalWelfareScholarships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstitutionalWelfareScholarshipRequirements",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    InstitutionalWelfareScholarshipId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstitutionalWelfareScholarshipRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstitutionalWelfareScholarshipRequirements_InstitutionalWelfareScholarships_InstitutionalWelfareScholarshipId",
                        column: x => x.InstitutionalWelfareScholarshipId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "InstitutionalWelfareScholarships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScholarshipStudents",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    InstitutionalWelfareScholarshipId = table.Column<Guid>(nullable: false),
                    StudentId = table.Column<Guid>(nullable: false),
                    Status = table.Column<byte>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScholarshipStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScholarshipStudents_InstitutionalWelfareScholarships_InstitutionalWelfareScholarshipId",
                        column: x => x.InstitutionalWelfareScholarshipId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "InstitutionalWelfareScholarships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScholarshipStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScholarshipStudentRequirements",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    ScholarshipStudentId = table.Column<Guid>(nullable: false),
                    InstitutionalWelfareScholarshipRequirementId = table.Column<Guid>(nullable: false),
                    FilePath = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScholarshipStudentRequirements", x => new { x.ScholarshipStudentId, x.InstitutionalWelfareScholarshipRequirementId });
                    table.ForeignKey(
                        name: "FK_ScholarshipStudentRequirements_InstitutionalWelfareScholarshipRequirements_InstitutionalWelfareScholarshipRequirementId",
                        column: x => x.InstitutionalWelfareScholarshipRequirementId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "InstitutionalWelfareScholarshipRequirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScholarshipStudentRequirements_ScholarshipStudents_ScholarshipStudentId",
                        column: x => x.ScholarshipStudentId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "ScholarshipStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceEvaluationQuestions_PerformanceEvaluationCriterionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions",
                column: "PerformanceEvaluationCriterionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentObservations_TermId",
                schema: "Intranet",
                table: "StudentObservations",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalReferredAppointments_ReferredByDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "ReferredByDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalReferredAppointments_ReferredToDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "ReferredToDoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalProcedures_UITId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures",
                column: "UITId");

            migrationBuilder.CreateIndex(
                name: "IX_Postulants_ExamCampusId",
                schema: "Admission",
                table: "Postulants",
                column: "ExamCampusId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermCampuses_ApplicationTermId",
                schema: "Admission",
                table: "ApplicationTermCampuses",
                column: "ApplicationTermId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermCampuses_CampusId",
                schema: "Admission",
                table: "ApplicationTermCampuses",
                column: "CampusId");

            migrationBuilder.CreateIndex(
                name: "IX_SanctionedPostulants_ApplicationTermId",
                schema: "Admission",
                table: "SanctionedPostulants",
                column: "ApplicationTermId");

            migrationBuilder.CreateIndex(
                name: "IX_SignedDocuments_UserId",
                schema: "DocumentaryProcedure",
                table: "SignedDocuments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Heritages_CatalogItemId",
                schema: "EconomicManagement",
                table: "Heritages",
                column: "CatalogItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalOutputItems_CatalogItemId",
                schema: "EconomicManagement",
                table: "InternalOutputItems",
                column: "CatalogItemId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalOutputItems_InternalOutputId",
                schema: "EconomicManagement",
                table: "InternalOutputItems",
                column: "InternalOutputId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalOutputs_DependencyId",
                schema: "EconomicManagement",
                table: "InternalOutputs",
                column: "DependencyId");

            migrationBuilder.CreateIndex(
                name: "IX_InternalOutputs_ToUserId",
                schema: "EconomicManagement",
                table: "InternalOutputs",
                column: "ToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CurriculumEquivalences_OldCurriculumId",
                schema: "Enrollment",
                table: "CurriculumEquivalences",
                column: "OldCurriculumId");

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionalWelfareScholarshipFormats_InstitutionalWelfareScholarshipId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareScholarshipFormats",
                column: "InstitutionalWelfareScholarshipId");

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionalWelfareScholarshipRequirements_InstitutionalWelfareScholarshipId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareScholarshipRequirements",
                column: "InstitutionalWelfareScholarshipId");

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionalWelfareScholarships_InstitutionalWelfareScholarshipTypeId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareScholarships",
                column: "InstitutionalWelfareScholarshipTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ScholarshipStudentRequirements_InstitutionalWelfareScholarshipRequirementId",
                schema: "InstitutionalWelfare",
                table: "ScholarshipStudentRequirements",
                column: "InstitutionalWelfareScholarshipRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_ScholarshipStudents_InstitutionalWelfareScholarshipId",
                schema: "InstitutionalWelfare",
                table: "ScholarshipStudents",
                column: "InstitutionalWelfareScholarshipId");

            migrationBuilder.CreateIndex(
                name: "IX_ScholarshipStudents_StudentId",
                schema: "InstitutionalWelfare",
                table: "ScholarshipStudents",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceEvaluationCriterions_PerformanceEvaluationTemplateId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions",
                column: "PerformanceEvaluationTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Postulants_Campuses_ExamCampusId",
                schema: "Admission",
                table: "Postulants",
                column: "ExamCampusId",
                principalSchema: "Enrollment",
                principalTable: "Campuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalProcedures_UITs_UITId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures",
                column: "UITId",
                principalSchema: "Generals",
                principalTable: "UITs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HistoricalReferredAppointments_AspNetUsers_ReferredByDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "ReferredByDoctorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HistoricalReferredAppointments_AspNetUsers_ReferredToDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "ReferredToDoctorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAppointments_AspNetUsers_DoctorId",
                schema: "Intranet",
                table: "MedicalAppointments",
                column: "DoctorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentObservations_Terms_TermId",
                schema: "Intranet",
                table: "StudentObservations",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicConsults_AspNetUsers_DoctorId",
                schema: "Intranet",
                table: "TopicConsults",
                column: "DoctorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PerformanceEvaluationQuestions_PerformanceEvaluationCriterions_PerformanceEvaluationCriterionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions",
                column: "PerformanceEvaluationCriterionId",
                principalSchema: "TeachingManagement",
                principalTable: "PerformanceEvaluationCriterions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Postulants_Campuses_ExamCampusId",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropForeignKey(
                name: "FK_ExternalProcedures_UITs_UITId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures");

            migrationBuilder.DropForeignKey(
                name: "FK_HistoricalReferredAppointments_AspNetUsers_ReferredByDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropForeignKey(
                name: "FK_HistoricalReferredAppointments_AspNetUsers_ReferredToDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAppointments_AspNetUsers_DoctorId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentObservations_Terms_TermId",
                schema: "Intranet",
                table: "StudentObservations");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicConsults_AspNetUsers_DoctorId",
                schema: "Intranet",
                table: "TopicConsults");

            migrationBuilder.DropForeignKey(
                name: "FK_PerformanceEvaluationQuestions_PerformanceEvaluationCriterions_PerformanceEvaluationCriterionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions");

            migrationBuilder.DropTable(
                name: "ApplicationTermCampuses",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "SanctionedPostulants",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "SignedDocuments",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropTable(
                name: "Heritages",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "InternalOutputItems",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "CurriculumEquivalences",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "InstitutionalWelfareScholarshipFormats",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "ScholarshipStudentRequirements",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "PerformanceEvaluationCriterions",
                schema: "TeachingManagement");

            migrationBuilder.DropTable(
                name: "InternalOutputs",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "InstitutionalWelfareScholarshipRequirements",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "ScholarshipStudents",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "InstitutionalWelfareScholarships",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "InstitutionalWelfareScholarshipTypes",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropIndex(
                name: "IX_PerformanceEvaluationQuestions_PerformanceEvaluationCriterionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions");

            migrationBuilder.DropIndex(
                name: "IX_StudentObservations_TermId",
                schema: "Intranet",
                table: "StudentObservations");

            migrationBuilder.DropIndex(
                name: "IX_HistoricalReferredAppointments_ReferredByDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropIndex(
                name: "IX_HistoricalReferredAppointments_ReferredToDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropIndex(
                name: "IX_ExternalProcedures_UITId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures");

            migrationBuilder.DropIndex(
                name: "IX_Postulants_ExamCampusId",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "EnabledCriterions",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationTemplates");

            migrationBuilder.DropColumn(
                name: "PerformanceEvaluationCriterionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Intranet",
                table: "StudentObservations");

            migrationBuilder.DropColumn(
                name: "AbsenceJustificationReason",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "AbsenceJustificationStatus",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "ReferredByDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropColumn(
                name: "ReferredToDoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments");

            migrationBuilder.DropColumn(
                name: "DeanResolution",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "DeanResolutionFile",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "RacialIdentity",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DeanResolution",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "DeanResolutionFile",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "UniversityAssemblyResolution",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.DropColumn(
                name: "UniversityAssemblyResolutionDate",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.DropColumn(
                name: "UniversityAssemblyResolutionFile",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "CoursesRecognition");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "CoursesRecognition");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "Enrollment",
                table: "CoursesRecognition");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "Enrollment",
                table: "CoursesRecognition");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "CoursesRecognition");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "CoursesRecognition");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "CourseEquivalences");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "CourseEquivalences");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "CourseEquivalences");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "CourseEquivalences");

            migrationBuilder.DropColumn(
                name: "UITId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures");

            migrationBuilder.DropColumn(
                name: "ExamCampusId",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "RacialIdentity",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.RenameTable(
                name: "VirtualClass",
                schema: "Laurassia",
                newName: "VirtualClasses",
                newSchema: "Laurassia");

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "DoctorId",
                schema: "Intranet",
                table: "TopicConsults",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "DoctorId",
                schema: "Intranet",
                table: "MedicalAppointments",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Intranet",
                table: "MedicalAppointments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateAt",
                schema: "EconomicManagement",
                table: "CatalogItems",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "DoctorSpecialties",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorSpecialties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoctorSpecialtyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Doctors_DoctorSpecialties_DoctorSpecialtyId",
                        column: x => x.DoctorSpecialtyId,
                        principalSchema: "Intranet",
                        principalTable: "DoctorSpecialties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Doctors_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TutorTutoringStudents_TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalAppointments_UserId",
                schema: "Intranet",
                table: "MedicalAppointments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalReferredAppointments_DoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalReferredAppointments_UserId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_DoctorSpecialtyId",
                schema: "Generals",
                table: "Doctors",
                column: "DoctorSpecialtyId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_UserId",
                schema: "Generals",
                table: "Doctors",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_HistoricalReferredAppointments_Doctors_DoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "DoctorId",
                principalSchema: "Generals",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HistoricalReferredAppointments_AspNetUsers_UserId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAppointments_Doctors_DoctorId",
                schema: "Intranet",
                table: "MedicalAppointments",
                column: "DoctorId",
                principalSchema: "Generals",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAppointments_AspNetUsers_UserId",
                schema: "Intranet",
                table: "MedicalAppointments",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicConsults_Doctors_DoctorId",
                schema: "Intranet",
                table: "TopicConsults",
                column: "DoctorId",
                principalSchema: "Generals",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_Terms_TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
