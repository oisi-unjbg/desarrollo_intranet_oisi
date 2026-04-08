using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_05102023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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
                name: "FK_EnrollmentFees_StudentScales_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularActivities_Terms_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropTable(
                name: "UserCafeteriaDailyAssistances",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "CafeteriaWeeklyScheduleTurnDetails",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "UserCafeteriaServiceTerms",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "CafeteriaWeeklySchedules",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "CafeteriaPostulations",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "CafeteriaServiceTermSchedules",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "CafeteriaServiceTerms",
                schema: "Cafeteria");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularActivities_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentFees_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropIndex(
                name: "IX_AcademicAgreements_CareerId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.DropIndex(
                name: "IX_AcademicAgreements_FacultyId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.DropColumn(
                name: "Benefit",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "InitialBenefit",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropColumn(
                name: "StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "Modality",
                schema: "Enrollment",
                table: "CourseTerms");

            migrationBuilder.DropColumn(
                name: "PurchaseNumber",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "CareerId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.DropColumn(
                name: "FacultyId",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.RenameColumn(
                name: "TraceNumber",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                newName: "UpdatedBy");

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerTrainings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerProfessionalSchools",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerOtherStudies",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerDiplomates",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AdditionalCredits",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InitialStudentBenefitId",
                schema: "Generals",
                table: "Students",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentBenefitId",
                schema: "Generals",
                table: "Students",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Generals",
                table: "StudentConditions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Generals",
                table: "StudentConditions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Generals",
                table: "StudentConditions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Generals",
                table: "StudentConditions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Generals",
                table: "StudentBenefits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Generals",
                table: "StudentBenefits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Generals",
                table: "StudentBenefits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Generals",
                table: "StudentBenefits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Modality",
                schema: "Enrollment",
                table: "Sections",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<bool>(
                name: "TeachingLoadEnabled",
                schema: "Enrollment",
                table: "Sections",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Admission",
                table: "Schools",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Admission",
                table: "Schools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Admission",
                table: "Schools",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Admission",
                table: "Schools",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Scale",
                table: "ScaleExtraMeritFields",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Scale",
                table: "ScaleExtraDemeritFields",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "OperationType",
                schema: "EconomicManagement",
                table: "Payments",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "JobExchange",
                table: "Languages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "JobExchange",
                table: "Languages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "JobExchange",
                table: "Languages",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "JobExchange",
                table: "Languages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EnableCafeteria",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<decimal>(
                name: "CreditCost",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "CreditCostConceptId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "EnrollmentFeeTemplates",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "EnrollmentFeeTemplates",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "EnrollmentFeeTemplates",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "EnrollmentFeeTemplates",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "EnrollmentFeeDetailTemplates",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "EnrollmentFeeDetailTemplates",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "EnrollmentFeeDetailTemplates",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "EnrollmentFeeDetailTemplates",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateFileDate",
                schema: "JobExchange",
                table: "CurriculumVitaes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardBrand",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardNumber",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TransactionDate",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AcademicAgreementFaculties",
                schema: "AcademicExchange",
                columns: table => new
                {
                    AcademicAgreementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FacultyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicAgreementFaculties", x => new { x.AcademicAgreementId, x.FacultyId });
                    table.ForeignKey(
                        name: "FK_AcademicAgreementFaculties_AcademicAgreements_AcademicAgreementId",
                        column: x => x.AcademicAgreementId,
                        principalSchema: "AcademicExchange",
                        principalTable: "AcademicAgreements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AcademicAgreementFaculties_Faculties_FacultyId",
                        column: x => x.FacultyId,
                        principalSchema: "Enrollment",
                        principalTable: "Faculties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CafeteriaStudentManagments",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InstitutionalRecordCategorizationByStudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaStudentManagments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafeteriaStudentManagments_InstitutionalRecordCategorizationByStudents_InstitutionalRecordCategorizationByStudentId",
                        column: x => x.InstitutionalRecordCategorizationByStudentId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "InstitutionalRecordCategorizationByStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CafeteriaTerms",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateBegin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaysPerWeek = table.Column<int>(type: "int", nullable: false),
                    HasBreakfast = table.Column<bool>(type: "bit", nullable: false),
                    BreakfastBegin = table.Column<TimeSpan>(type: "time", nullable: false),
                    BreakfastEnd = table.Column<TimeSpan>(type: "time", nullable: false),
                    HasLunch = table.Column<bool>(type: "bit", nullable: false),
                    LunchBegin = table.Column<TimeSpan>(type: "time", nullable: false),
                    LunchEnd = table.Column<TimeSpan>(type: "time", nullable: false),
                    HasDinner = table.Column<bool>(type: "bit", nullable: false),
                    DinnerBegin = table.Column<TimeSpan>(type: "time", nullable: false),
                    DinnerEnd = table.Column<TimeSpan>(type: "time", nullable: false),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaTerms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafeteriaTerms_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CareerCourseEquivalences",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquivalenceCoureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareerCourseEquivalences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CareerCourseEquivalences_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "Enrollment",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CareerCourseEquivalences_Courses_EquivalenceCoureId",
                        column: x => x.EquivalenceCoureId,
                        principalSchema: "Enrollment",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DeferredExamStudentCorrections",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeferredExamStudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OldGrade = table.Column<int>(type: "int", nullable: true),
                    NewGrade = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatorIP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Observations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeferredExamStudentCorrections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeferredExamStudentCorrections_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DeferredExamStudentCorrections_DeferredExamStudents_DeferredExamStudentId",
                        column: x => x.DeferredExamStudentId,
                        principalSchema: "Intranet",
                        principalTable: "DeferredExamStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FormationBanners",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationBanners", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MedicalAppointmentRequests",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StartTimeMedicalCare = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTimeMedicalCare = table.Column<DateTime>(type: "datetime2", nullable: false),
                    State = table.Column<int>(type: "int", nullable: false),
                    MedicalAppointmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalAppointmentRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalAppointmentRequests_AspNetUsers_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MedicalAppointmentRequests_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MedicalAppointmentRequests_MedicalAppointments_MedicalAppointmentId",
                        column: x => x.MedicalAppointmentId,
                        principalSchema: "Intranet",
                        principalTable: "MedicalAppointments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PostulantBenefits",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaternalSurname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaternalSurname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Document = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ApplicationTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostulantBenefits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PostulantBenefits_ApplicationTerms_ApplicationTermId",
                        column: x => x.ApplicationTermId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PostulantBenefits_AspNetUsers_ParentUserId",
                        column: x => x.ParentUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RoleManuals",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Solution = table.Column<int>(type: "int", nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleManuals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoleManuals_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SpecialCaseChanges",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecialCaseChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpecialCaseChanges_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpecialEnrollmentFeeDetails",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MinCredits = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxCredits = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FeeNumber = table.Column<int>(type: "int", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WasGenerated = table.Column<bool>(type: "bit", nullable: false),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpecialEnrollmentFeeDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpecialEnrollmentFeeDetails_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TeacherEvaluationTokens",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EvaluationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CourseUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExpirationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodeHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherEvaluationTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherEvaluationTokens_CourseUnits_CourseUnitId",
                        column: x => x.CourseUnitId,
                        principalSchema: "Enrollment",
                        principalTable: "CourseUnits",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherEvaluationTokens_Evaluations_EvaluationId",
                        column: x => x.EvaluationId,
                        principalSchema: "Enrollment",
                        principalTable: "Evaluations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherEvaluationTokens_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherEvaluationTokens_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "TutoringFacultyCoordinators",
                schema: "Tutoring",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    FacultyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TutoringFacultyCoordinators", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TutoringFacultyCoordinators_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TutoringFacultyCoordinators_Faculties_FacultyId",
                        column: x => x.FacultyId,
                        principalSchema: "Enrollment",
                        principalTable: "Faculties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkerLanguageStudies",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InstitutionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LanguageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: true),
                    WorkerStudyModality = table.Column<int>(type: "int", nullable: true),
                    StudyDocument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerLanguageStudies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerLanguageStudies_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerLanguageStudies_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalSchema: "JobExchange",
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkInteractionCommunications",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CareerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkInteractionCommunications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkInteractionCommunications_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CafeteriaWeeks",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CafeteriaTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateBegin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaWeeks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafeteriaWeeks_CafeteriaTerms_CafeteriaTermId",
                        column: x => x.CafeteriaTermId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CafeteriaDays",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CafeteriaWeekId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaDays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafeteriaDays_CafeteriaWeeks_CafeteriaWeekId",
                        column: x => x.CafeteriaWeekId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaWeeks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CafeteriaAssistances",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CafeteriaDayId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsAbsent = table.Column<bool>(type: "bit", nullable: false),
                    CafeteriaStudentManagmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaAssistances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafeteriaAssistances_CafeteriaDays_CafeteriaDayId",
                        column: x => x.CafeteriaDayId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaDays",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CafeteriaAssistances_CafeteriaStudentManagments_CafeteriaStudentManagmentId",
                        column: x => x.CafeteriaStudentManagmentId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaStudentManagments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_InitialStudentBenefitId",
                schema: "Generals",
                table: "Students",
                column: "InitialStudentBenefitId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_StudentBenefitId",
                schema: "Generals",
                table: "Students",
                column: "StudentBenefitId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularActivityStudents_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularActivities_Code",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                column: "Code",
                unique: true,
                filter: "[Code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFeeTerms_CreditCostConceptId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms",
                column: "CreditCostConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicAgreementFaculties_FacultyId",
                schema: "AcademicExchange",
                table: "AcademicAgreementFaculties",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaAssistances_CafeteriaDayId",
                schema: "Cafeteria",
                table: "CafeteriaAssistances",
                column: "CafeteriaDayId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaAssistances_CafeteriaStudentManagmentId",
                schema: "Cafeteria",
                table: "CafeteriaAssistances",
                column: "CafeteriaStudentManagmentId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaDays_CafeteriaWeekId",
                schema: "Cafeteria",
                table: "CafeteriaDays",
                column: "CafeteriaWeekId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaStudentManagments_InstitutionalRecordCategorizationByStudentId",
                schema: "Cafeteria",
                table: "CafeteriaStudentManagments",
                column: "InstitutionalRecordCategorizationByStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaTerms_TermId",
                schema: "Cafeteria",
                table: "CafeteriaTerms",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaWeeks_CafeteriaTermId",
                schema: "Cafeteria",
                table: "CafeteriaWeeks",
                column: "CafeteriaTermId");

            migrationBuilder.CreateIndex(
                name: "IX_CareerCourseEquivalences_CourseId",
                schema: "TeachingManagement",
                table: "CareerCourseEquivalences",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_CareerCourseEquivalences_EquivalenceCoureId",
                schema: "TeachingManagement",
                table: "CareerCourseEquivalences",
                column: "EquivalenceCoureId");

            migrationBuilder.CreateIndex(
                name: "IX_DeferredExamStudentCorrections_DeferredExamStudentId",
                schema: "Intranet",
                table: "DeferredExamStudentCorrections",
                column: "DeferredExamStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_DeferredExamStudentCorrections_TeacherId",
                schema: "Intranet",
                table: "DeferredExamStudentCorrections",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalAppointmentRequests_DoctorId",
                schema: "Intranet",
                table: "MedicalAppointmentRequests",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalAppointmentRequests_MedicalAppointmentId",
                schema: "Intranet",
                table: "MedicalAppointmentRequests",
                column: "MedicalAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalAppointmentRequests_UserId",
                schema: "Intranet",
                table: "MedicalAppointmentRequests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PostulantBenefits_ApplicationTermId",
                schema: "Admission",
                table: "PostulantBenefits",
                column: "ApplicationTermId");

            migrationBuilder.CreateIndex(
                name: "IX_PostulantBenefits_ParentUserId",
                schema: "Admission",
                table: "PostulantBenefits",
                column: "ParentUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleManuals_RoleId",
                schema: "Generals",
                table: "RoleManuals",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecialCaseChanges_StudentId",
                schema: "Intranet",
                table: "SpecialCaseChanges",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecialEnrollmentFeeDetails_TermId",
                schema: "Enrollment",
                table: "SpecialEnrollmentFeeDetails",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherEvaluationTokens_CourseUnitId",
                schema: "Intranet",
                table: "TeacherEvaluationTokens",
                column: "CourseUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherEvaluationTokens_EvaluationId",
                schema: "Intranet",
                table: "TeacherEvaluationTokens",
                column: "EvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherEvaluationTokens_SectionId",
                schema: "Intranet",
                table: "TeacherEvaluationTokens",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherEvaluationTokens_TeacherId",
                schema: "Intranet",
                table: "TeacherEvaluationTokens",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TutoringFacultyCoordinators_FacultyId",
                schema: "Tutoring",
                table: "TutoringFacultyCoordinators",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_TutoringFacultyCoordinators_UserId",
                schema: "Tutoring",
                table: "TutoringFacultyCoordinators",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerLanguageStudies_LanguageId",
                schema: "Scale",
                table: "WorkerLanguageStudies",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerLanguageStudies_UserId",
                schema: "Scale",
                table: "WorkerLanguageStudies",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkInteractionCommunications_CareerId",
                schema: "JobExchange",
                table: "WorkInteractionCommunications",
                column: "CareerId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFeeTerms_Concepts_CreditCostConceptId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms",
                column: "CreditCostConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularActivityStudents_Terms_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_studentBenefits_InitialStudentBenefitId",
                schema: "Generals",
                table: "Students",
                column: "InitialStudentBenefitId",
                principalSchema: "Generals",
                principalTable: "StudentBenefits",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_studentBenefits_StudentBenefitId",
                schema: "Generals",
                table: "Students",
                column: "StudentBenefitId",
                principalSchema: "Generals",
                principalTable: "StudentBenefits",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFeeTerms_Concepts_CreditCostConceptId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularActivityStudents_Terms_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_studentBenefits_InitialStudentBenefitId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_studentBenefits_StudentBenefitId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropTable(
                name: "AcademicAgreementFaculties",
                schema: "AcademicExchange");

            migrationBuilder.DropTable(
                name: "CafeteriaAssistances",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "CareerCourseEquivalences",
                schema: "TeachingManagement");

            migrationBuilder.DropTable(
                name: "DeferredExamStudentCorrections",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "FormationBanners",
                schema: "ContinuingEducation");

            migrationBuilder.DropTable(
                name: "MedicalAppointmentRequests",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "PostulantBenefits",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "RoleManuals",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "SpecialCaseChanges",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "SpecialEnrollmentFeeDetails",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "TeacherEvaluationTokens",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "TutoringFacultyCoordinators",
                schema: "Tutoring");

            migrationBuilder.DropTable(
                name: "WorkerLanguageStudies",
                schema: "Scale");

            migrationBuilder.DropTable(
                name: "WorkInteractionCommunications",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "CafeteriaDays",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "CafeteriaStudentManagments",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "CafeteriaWeeks",
                schema: "Cafeteria");

            migrationBuilder.DropTable(
                name: "CafeteriaTerms",
                schema: "Cafeteria");

            migrationBuilder.DropIndex(
                name: "IX_Students_InitialStudentBenefitId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_StudentBenefitId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularActivityStudents_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularActivities_Code",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentFeeTerms_CreditCostConceptId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerTrainings");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerTechnicalStudies");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerSecondSpecialties");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerSchoolDegrees");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerProfessionalSchools");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerOtherStudies");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerDiplomates");

            migrationBuilder.DropColumn(
                name: "WorkerStudyModality",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropColumn(
                name: "AdditionalCredits",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures");

            migrationBuilder.DropColumn(
                name: "InitialStudentBenefitId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "StudentBenefitId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Generals",
                table: "StudentConditions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Generals",
                table: "StudentConditions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Generals",
                table: "StudentConditions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Generals",
                table: "StudentConditions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Generals",
                table: "StudentBenefits");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Generals",
                table: "StudentBenefits");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Generals",
                table: "StudentBenefits");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Generals",
                table: "StudentBenefits");

            migrationBuilder.DropColumn(
                name: "Modality",
                schema: "Enrollment",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "TeachingLoadEnabled",
                schema: "Enrollment",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Admission",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Admission",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Admission",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Admission",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Scale",
                table: "ScaleExtraMeritFields");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Scale",
                table: "ScaleExtraDemeritFields");

            migrationBuilder.DropColumn(
                name: "OperationType",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "JobExchange",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "JobExchange",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "JobExchange",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "JobExchange",
                table: "Languages");

            migrationBuilder.DropColumn(
                name: "EnableCafeteria",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents");

            migrationBuilder.DropColumn(
                name: "CreditCost",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms");

            migrationBuilder.DropColumn(
                name: "CreditCostConceptId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "EnrollmentFeeTemplates");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "EnrollmentFeeTemplates");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "EnrollmentFeeTemplates");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "EnrollmentFeeTemplates");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "EnrollmentFeeDetailTemplates");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "EnrollmentFeeDetailTemplates");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "EnrollmentFeeDetailTemplates");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "EnrollmentFeeDetailTemplates");

            migrationBuilder.DropColumn(
                name: "UpdateFileDate",
                schema: "JobExchange",
                table: "CurriculumVitaes");

            migrationBuilder.DropColumn(
                name: "CardBrand",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "CardNumber",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "TransactionDate",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                newName: "TraceNumber");

            migrationBuilder.AddColumn<byte>(
                name: "Benefit",
                schema: "Generals",
                table: "Students",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "InitialBenefit",
                schema: "Generals",
                table: "Students",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Modality",
                schema: "Enrollment",
                table: "CourseTerms",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<int>(
                name: "PurchaseNumber",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "State",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
                name: "CafeteriaServiceTerms",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateBegin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DaysPerWeek = table.Column<int>(type: "int", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeeksPerTerm = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaServiceTerms", x => x.Id);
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
                name: "CafeteriaServiceTermSchedules",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CafeteriaServiceTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateBegin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeekNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaServiceTermSchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafeteriaServiceTermSchedules_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CafeteriaServiceTermSchedules_CafeteriaServiceTerms_CafeteriaServiceTermId",
                        column: x => x.CafeteriaServiceTermId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaServiceTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserCafeteriaServiceTerms",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CafeteriaPostulationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CafeteriaServiceTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OwnerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCafeteriaServiceTerms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserCafeteriaServiceTerms_AspNetUsers_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserCafeteriaServiceTerms_CafeteriaPostulations_CafeteriaPostulationId",
                        column: x => x.CafeteriaPostulationId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaPostulations",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserCafeteriaServiceTerms_CafeteriaServiceTerms_CafeteriaServiceTermId",
                        column: x => x.CafeteriaServiceTermId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaServiceTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserCafeteriaServiceTerms_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CafeteriaWeeklySchedules",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CafeteriaServiceTermScheduleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaWeeklySchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafeteriaWeeklySchedules_CafeteriaServiceTermSchedules_CafeteriaServiceTermScheduleId",
                        column: x => x.CafeteriaServiceTermScheduleId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaServiceTermSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CafeteriaWeeklyScheduleTurnDetails",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CafeteriaWeeklyScheduleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MenuPlateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafeteriaWeeklyScheduleTurnDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafeteriaWeeklyScheduleTurnDetails_CafeteriaWeeklySchedules_CafeteriaWeeklyScheduleId",
                        column: x => x.CafeteriaWeeklyScheduleId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaWeeklySchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CafeteriaWeeklyScheduleTurnDetails_MenuPlates_MenuPlateId",
                        column: x => x.MenuPlateId,
                        principalSchema: "Cafeteria",
                        principalTable: "MenuPlates",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserCafeteriaDailyAssistances",
                schema: "Cafeteria",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CafeteriaWeeklyScheduleTurnDetailId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserCafeteriaServiceTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsAbsent = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCafeteriaDailyAssistances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserCafeteriaDailyAssistances_CafeteriaWeeklyScheduleTurnDetails_CafeteriaWeeklyScheduleTurnDetailId",
                        column: x => x.CafeteriaWeeklyScheduleTurnDetailId,
                        principalSchema: "Cafeteria",
                        principalTable: "CafeteriaWeeklyScheduleTurnDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserCafeteriaDailyAssistances_UserCafeteriaServiceTerms_UserCafeteriaServiceTermId",
                        column: x => x.UserCafeteriaServiceTermId,
                        principalSchema: "Cafeteria",
                        principalTable: "UserCafeteriaServiceTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularActivities_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFees_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "StudentScaleId");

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
                name: "IX_CafeteriaServiceTermSchedules_CafeteriaServiceTermId",
                schema: "Cafeteria",
                table: "CafeteriaServiceTermSchedules",
                column: "CafeteriaServiceTermId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaServiceTermSchedules_OwnerId",
                schema: "Cafeteria",
                table: "CafeteriaServiceTermSchedules",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaWeeklySchedules_CafeteriaServiceTermScheduleId",
                schema: "Cafeteria",
                table: "CafeteriaWeeklySchedules",
                column: "CafeteriaServiceTermScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaWeeklyScheduleTurnDetails_CafeteriaWeeklyScheduleId",
                schema: "Cafeteria",
                table: "CafeteriaWeeklyScheduleTurnDetails",
                column: "CafeteriaWeeklyScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_CafeteriaWeeklyScheduleTurnDetails_MenuPlateId",
                schema: "Cafeteria",
                table: "CafeteriaWeeklyScheduleTurnDetails",
                column: "MenuPlateId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCafeteriaDailyAssistances_CafeteriaWeeklyScheduleTurnDetailId",
                schema: "Cafeteria",
                table: "UserCafeteriaDailyAssistances",
                column: "CafeteriaWeeklyScheduleTurnDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCafeteriaDailyAssistances_UserCafeteriaServiceTermId",
                schema: "Cafeteria",
                table: "UserCafeteriaDailyAssistances",
                column: "UserCafeteriaServiceTermId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCafeteriaServiceTerms_CafeteriaPostulationId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms",
                column: "CafeteriaPostulationId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCafeteriaServiceTerms_CafeteriaServiceTermId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms",
                column: "CafeteriaServiceTermId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCafeteriaServiceTerms_OwnerId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms",
                column: "OwnerId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCafeteriaServiceTerms_StudentId",
                schema: "Cafeteria",
                table: "UserCafeteriaServiceTerms",
                column: "StudentId");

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
                name: "FK_EnrollmentFees_StudentScales_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "StudentScaleId",
                principalSchema: "Generals",
                principalTable: "StudentScales",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularActivities_Terms_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
