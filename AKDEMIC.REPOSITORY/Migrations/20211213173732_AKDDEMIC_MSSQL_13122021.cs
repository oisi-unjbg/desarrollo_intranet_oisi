using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDDEMIC_MSSQL_13122021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyAnswers_ApplicationTermSurveyAnswerId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyQuestions_ApplicationTermSurveyQuestionId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_RelatedPerformanceEvaluationTemplates_PerformanceEvaluations_PerformanceEvaluationId",
                schema: "TeachingManagement",
                table: "RelatedPerformanceEvaluationTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_RelatedPerformanceEvaluationTemplates_PerformanceEvaluationTemplates_PerformanceEvaluationTemplateId",
                schema: "TeachingManagement",
                table: "RelatedPerformanceEvaluationTemplates");

            migrationBuilder.DropTable(
                name: "InternshipValidationRequests",
                schema: "PreprofesionalPractice");

            migrationBuilder.EnsureSchema(
                name: "ContinuingEducation");

            migrationBuilder.EnsureSchema(
                name: "WeeklyInternshipProgress");

            migrationBuilder.EnsureSchema(
                name: "WeeklyInternshipProgressDetails");

            migrationBuilder.RenameIndex(
                name: "IX_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyQuestionId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                newName: "IX_ApplicationTermSurveyQuestion");

            migrationBuilder.RenameIndex(
                name: "IX_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyAnswerId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                newName: "IX_ApplicationTermSurveyAnswer");

            migrationBuilder.AddColumn<string>(
                name: "TeacherRaitingDescription",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationRubrics",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsExonerable",
                schema: "Enrollment",
                table: "AcademicYearCourses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "FormationActivityTypes",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationActivityTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FormationCourses",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Requirement = table.Column<string>(nullable: true),
                    Place = table.Column<string>(nullable: true),
                    CareerId = table.Column<Guid>(nullable: false),
                    Duration = table.Column<string>(nullable: true),
                    Modality = table.Column<string>(nullable: true),
                    Start = table.Column<DateTime>(nullable: false),
                    End = table.Column<DateTime>(nullable: false),
                    Vacancies = table.Column<byte>(nullable: false),
                    Image = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationCourses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormationCourses_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WelfareConvocations",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false),
                    Code = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    PostulationStartDate = table.Column<DateTime>(nullable: false),
                    PostulationEndDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WelfareConvocations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InternshipAspects",
                schema: "PreprofesionalPractice",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipAspects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InternshipRequests",
                schema: "PreprofesionalPractice",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false),
                    Status = table.Column<byte>(nullable: false),
                    WorkCenter = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    Address = table.Column<string>(nullable: true),
                    Schedule = table.Column<string>(nullable: true),
                    DutyManager = table.Column<string>(nullable: true),
                    DutyManagerInformation = table.Column<string>(nullable: true),
                    CareerDirectorValidationDate = table.Column<DateTime>(nullable: true),
                    CareerDirectorId = table.Column<string>(nullable: true),
                    DepartmentDirectorValidationDate = table.Column<DateTime>(nullable: true),
                    DepartmentDirectorId = table.Column<string>(nullable: true),
                    AdviserId = table.Column<string>(nullable: true),
                    DevelopmentPlanDateTime = table.Column<DateTime>(nullable: true),
                    PartialReportDateTime = table.Column<DateTime>(nullable: true),
                    FinalReportDateTime = table.Column<DateTime>(nullable: true),
                    File = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipValidationRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternshipValidationRequests_AspNetUsers_AdviserId",
                        column: x => x.AdviserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InternshipValidationRequests_AspNetUsers_CareerDirectorId",
                        column: x => x.CareerDirectorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InternshipValidationRequests_AspNetUsers_DepartmentDirectorId",
                        column: x => x.DepartmentDirectorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InternshipValidationRequests_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PresentationLetters",
                schema: "PreprofesionalPractice",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false),
                    Code = table.Column<string>(nullable: true),
                    Workplace = table.Column<string>(nullable: true),
                    AddressedTo = table.Column<string>(nullable: true),
                    Position = table.Column<string>(nullable: true),
                    Days = table.Column<int>(nullable: false),
                    FinalDocumentUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PresentationLetters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PresentationLetters_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FormationActivities",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    ActivityTypeId = table.Column<Guid>(nullable: false),
                    IsPrivate = table.Column<bool>(nullable: false),
                    Image = table.Column<string>(nullable: true),
                    DateTime = table.Column<DateTime>(nullable: false),
                    Location = table.Column<string>(nullable: true),
                    To = table.Column<string>(nullable: true),
                    Price = table.Column<decimal>(nullable: false),
                    Objective = table.Column<string>(nullable: true),
                    Strategy = table.Column<string>(nullable: true),
                    Activities = table.Column<string>(nullable: true),
                    Competencies = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormationActivities_FormationActivityTypes_ActivityTypeId",
                        column: x => x.ActivityTypeId,
                        principalSchema: "ContinuingEducation",
                        principalTable: "FormationActivityTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FormationCourseExhibitors",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CourseId = table.Column<Guid>(nullable: false),
                    Responsible = table.Column<string>(nullable: true),
                    Topic = table.Column<string>(nullable: true),
                    OriginOrganization = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationCourseExhibitors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormationCourseExhibitors_FormationCourses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "ContinuingEducation",
                        principalTable: "FormationCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FormationRegisterCourses",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CourseId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    PaternalSurname = table.Column<string>(nullable: true),
                    MaternalSurname = table.Column<string>(nullable: true),
                    Dni = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Cellphone = table.Column<string>(nullable: true),
                    IsInternal = table.Column<bool>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false),
                    Age = table.Column<string>(nullable: true),
                    Address = table.Column<string>(nullable: true),
                    StudyLevel = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationRegisterCourses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormationRegisterCourses_FormationCourses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "ContinuingEducation",
                        principalTable: "FormationCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FormationRegisterCourses_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WelfareConvocationFormats",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Code = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true),
                    WelfareConvocationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WelfareConvocationFormats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WelfareConvocationFormats_WelfareConvocations_WelfareConvocationId",
                        column: x => x.WelfareConvocationId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "WelfareConvocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WelfareConvocationPostulants",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false),
                    WelfareConvocationId = table.Column<Guid>(nullable: false),
                    Status = table.Column<byte>(nullable: false),
                    AdmissionDate = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WelfareConvocationPostulants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WelfareConvocationPostulants_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WelfareConvocationPostulants_WelfareConvocations_WelfareConvocationId",
                        column: x => x.WelfareConvocationId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "WelfareConvocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WelfareConvocationRequirements",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Code = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    WelfareConvocationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WelfareConvocationRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WelfareConvocationRequirements_WelfareConvocations_WelfareConvocationId",
                        column: x => x.WelfareConvocationId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "WelfareConvocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InternshipDevelopments",
                schema: "PreprofesionalPractice",
                columns: table => new
                {
                    InternshipAspectId = table.Column<Guid>(nullable: false),
                    InternshipRequestId = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipDevelopmentPlans", x => new { x.InternshipAspectId, x.InternshipRequestId });
                    table.ForeignKey(
                        name: "FK_InternshipDevelopmentPlans_InternshipAspects_InternshipAspectId",
                        column: x => x.InternshipAspectId,
                        principalSchema: "PreprofesionalPractice",
                        principalTable: "InternshipAspects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InternshipDevelopmentPlans_InternshipValidationRequests_InternshipRequestId",
                        column: x => x.InternshipRequestId,
                        principalSchema: "PreprofesionalPractice",
                        principalTable: "InternshipRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InternshipRequests",
                schema: "WeeklyInternshipProgress",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    InternshipRequestId = table.Column<Guid>(nullable: false),
                    Week = table.Column<int>(nullable: false),
                    IsConfirmed = table.Column<bool>(nullable: false),
                    ConfirmeDateTime = table.Column<DateTime>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklyInternshipProgress", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeeklyInternshipProgress_InternshipValidationRequests_InternshipRequestId",
                        column: x => x.InternshipRequestId,
                        principalSchema: "PreprofesionalPractice",
                        principalTable: "InternshipRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WelfareConvocationPostulantFiles",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    WelfareConvocationPostulantId = table.Column<Guid>(nullable: false),
                    WelfareConvocationRequirementId = table.Column<Guid>(nullable: false),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WelfareConvocationPostulantFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WelfareConvocationPostulantFiles_WelfareConvocationPostulants_WelfareConvocationPostulantId",
                        column: x => x.WelfareConvocationPostulantId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "WelfareConvocationPostulants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WelfareConvocationPostulantFiles_WelfareConvocationRequirements_WelfareConvocationRequirementId",
                        column: x => x.WelfareConvocationRequirementId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "WelfareConvocationRequirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InternshipRequests",
                schema: "WeeklyInternshipProgressDetails",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    WeeklyInternshipProgressId = table.Column<Guid>(nullable: false),
                    InternshipAspectId = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklyInternshipProgressDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeeklyInternshipProgressDetails_InternshipAspects_InternshipAspectId",
                        column: x => x.InternshipAspectId,
                        principalSchema: "PreprofesionalPractice",
                        principalTable: "InternshipAspects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WeeklyInternshipProgressDetails_WeeklyInternshipProgress_WeeklyInternshipProgressId",
                        column: x => x.WeeklyInternshipProgressId,
                        principalSchema: "WeeklyInternshipProgress",
                        principalTable: "InternshipRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_PaymentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationActivities_ActivityTypeId",
                schema: "ContinuingEducation",
                table: "FormationActivities",
                column: "ActivityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationCourseExhibitors_CourseId",
                schema: "ContinuingEducation",
                table: "FormationCourseExhibitors",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationCourses_CareerId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                column: "CareerId");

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

            migrationBuilder.CreateIndex(
                name: "IX_WelfareConvocationFormats_WelfareConvocationId",
                schema: "InstitutionalWelfare",
                table: "WelfareConvocationFormats",
                column: "WelfareConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_WelfareConvocationPostulantFiles_WelfareConvocationPostulantId",
                schema: "InstitutionalWelfare",
                table: "WelfareConvocationPostulantFiles",
                column: "WelfareConvocationPostulantId");

            migrationBuilder.CreateIndex(
                name: "IX_WelfareConvocationPostulantFiles_WelfareConvocationRequirementId",
                schema: "InstitutionalWelfare",
                table: "WelfareConvocationPostulantFiles",
                column: "WelfareConvocationRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_WelfareConvocationPostulants_StudentId",
                schema: "InstitutionalWelfare",
                table: "WelfareConvocationPostulants",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_WelfareConvocationPostulants_WelfareConvocationId",
                schema: "InstitutionalWelfare",
                table: "WelfareConvocationPostulants",
                column: "WelfareConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_WelfareConvocationRequirements_WelfareConvocationId",
                schema: "InstitutionalWelfare",
                table: "WelfareConvocationRequirements",
                column: "WelfareConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipDevelopmentPlans_InternshipRequestId",
                schema: "PreprofesionalPractice",
                table: "InternshipDevelopments",
                column: "InternshipRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipValidationRequests_AdviserId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                column: "AdviserId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipValidationRequests_CareerDirectorId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                column: "CareerDirectorId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipValidationRequests_DepartmentDirectorId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                column: "DepartmentDirectorId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipValidationRequests_StudentId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_PresentationLetters_StudentId",
                schema: "PreprofesionalPractice",
                table: "PresentationLetters",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyInternshipProgress_InternshipRequestId",
                schema: "WeeklyInternshipProgress",
                table: "InternshipRequests",
                column: "InternshipRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyInternshipProgressDetails_InternshipAspectId",
                schema: "WeeklyInternshipProgressDetails",
                table: "InternshipRequests",
                column: "InternshipAspectId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyInternshipProgressDetails_WeeklyInternshipProgressId",
                schema: "WeeklyInternshipProgressDetails",
                table: "InternshipRequests",
                column: "WeeklyInternshipProgressId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationTermSurveyAnswer",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                column: "ApplicationTermSurveyAnswerId",
                principalSchema: "Admission",
                principalTable: "ApplicationTermSurveyAnswers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationTermSurveyQuestion",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                column: "ApplicationTermSurveyQuestionId",
                principalSchema: "Admission",
                principalTable: "ApplicationTermSurveyQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_Payments_PaymentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "PaymentId",
                principalSchema: "EconomicManagement",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PerformanceEvaluation",
                schema: "TeachingManagement",
                table: "RelatedPerformanceEvaluationTemplates",
                column: "PerformanceEvaluationId",
                principalSchema: "TeachingManagement",
                principalTable: "PerformanceEvaluations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PerformanceEvaluationTemplate",
                schema: "TeachingManagement",
                table: "RelatedPerformanceEvaluationTemplates",
                column: "PerformanceEvaluationTemplateId",
                principalSchema: "TeachingManagement",
                principalTable: "PerformanceEvaluationTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationTermSurveyAnswer",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_ApplicationTermSurveyQuestion",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_Payments_PaymentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_PerformanceEvaluation",
                schema: "TeachingManagement",
                table: "RelatedPerformanceEvaluationTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_PerformanceEvaluationTemplate",
                schema: "TeachingManagement",
                table: "RelatedPerformanceEvaluationTemplates");

            migrationBuilder.DropTable(
                name: "FormationActivities",
                schema: "ContinuingEducation");

            migrationBuilder.DropTable(
                name: "FormationCourseExhibitors",
                schema: "ContinuingEducation");

            migrationBuilder.DropTable(
                name: "FormationRegisterCourses",
                schema: "ContinuingEducation");

            migrationBuilder.DropTable(
                name: "WelfareConvocationFormats",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "WelfareConvocationPostulantFiles",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "InternshipDevelopments",
                schema: "PreprofesionalPractice");

            migrationBuilder.DropTable(
                name: "PresentationLetters",
                schema: "PreprofesionalPractice");

            migrationBuilder.DropTable(
                name: "InternshipRequests",
                schema: "WeeklyInternshipProgressDetails");

            migrationBuilder.DropTable(
                name: "FormationActivityTypes",
                schema: "ContinuingEducation");

            migrationBuilder.DropTable(
                name: "FormationCourses",
                schema: "ContinuingEducation");

            migrationBuilder.DropTable(
                name: "WelfareConvocationPostulants",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "WelfareConvocationRequirements",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "InternshipAspects",
                schema: "PreprofesionalPractice");

            migrationBuilder.DropTable(
                name: "InternshipRequests",
                schema: "WeeklyInternshipProgress");

            migrationBuilder.DropTable(
                name: "WelfareConvocations",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "InternshipRequests",
                schema: "PreprofesionalPractice");

            migrationBuilder.DropIndex(
                name: "IX_ExtraordinaryEvaluationStudents_PaymentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "TeacherRaitingDescription",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationRubrics");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "IsExonerable",
                schema: "Enrollment",
                table: "AcademicYearCourses");

            migrationBuilder.RenameIndex(
                name: "IX_ApplicationTermSurveyQuestion",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                newName: "IX_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyQuestionId");

            migrationBuilder.RenameIndex(
                name: "IX_ApplicationTermSurveyAnswer",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                newName: "IX_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyAnswerId");

            migrationBuilder.CreateTable(
                name: "InternshipValidationRequests",
                schema: "PreprofesionalPractice",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdviserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CareerDirectorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CareerDirectorValidationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentDirectorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    DepartmentDirectorValidationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DutyManager = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DutyManagerInformation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    File = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Schedule = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkCenter = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InternshipValidationRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InternshipValidationRequests_AspNetUsers_AdviserId",
                        column: x => x.AdviserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InternshipValidationRequests_AspNetUsers_CareerDirectorId",
                        column: x => x.CareerDirectorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InternshipValidationRequests_AspNetUsers_DepartmentDirectorId",
                        column: x => x.DepartmentDirectorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InternshipValidationRequests_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InternshipValidationRequests_AdviserId",
                schema: "PreprofesionalPractice",
                table: "InternshipValidationRequests",
                column: "AdviserId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipValidationRequests_CareerDirectorId",
                schema: "PreprofesionalPractice",
                table: "InternshipValidationRequests",
                column: "CareerDirectorId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipValidationRequests_DepartmentDirectorId",
                schema: "PreprofesionalPractice",
                table: "InternshipValidationRequests",
                column: "DepartmentDirectorId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipValidationRequests_StudentId",
                schema: "PreprofesionalPractice",
                table: "InternshipValidationRequests",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyAnswers_ApplicationTermSurveyAnswerId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                column: "ApplicationTermSurveyAnswerId",
                principalSchema: "Admission",
                principalTable: "ApplicationTermSurveyAnswers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyQuestions_ApplicationTermSurveyQuestionId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                column: "ApplicationTermSurveyQuestionId",
                principalSchema: "Admission",
                principalTable: "ApplicationTermSurveyQuestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RelatedPerformanceEvaluationTemplates_PerformanceEvaluations_PerformanceEvaluationId",
                schema: "TeachingManagement",
                table: "RelatedPerformanceEvaluationTemplates",
                column: "PerformanceEvaluationId",
                principalSchema: "TeachingManagement",
                principalTable: "PerformanceEvaluations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RelatedPerformanceEvaluationTemplates_PerformanceEvaluationTemplates_PerformanceEvaluationTemplateId",
                schema: "TeachingManagement",
                table: "RelatedPerformanceEvaluationTemplates",
                column: "PerformanceEvaluationTemplateId",
                principalSchema: "TeachingManagement",
                principalTable: "PerformanceEvaluationTemplates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
