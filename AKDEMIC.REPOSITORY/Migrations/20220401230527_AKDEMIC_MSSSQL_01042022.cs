using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSSQL_01042022 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Procedures_ProcedureFolders_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordHistories_UserProcedures_UserProcedureId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropTable(
                name: "PaymentConceptStatuses",
                schema: "EconomicManagement");

            migrationBuilder.DropIndex(
                name: "IX_RecordHistories_UserProcedureId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropIndex(
                name: "IX_Procedures_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "Date",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "Flag",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "QualificationDate",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "QualificationTeacherId",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "EndTerm",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "StartTerm",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "UserProcedureId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "IsForGraduatedStudents",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.AddColumn<bool>(
                name: "Enabled",
                schema: "TeachingManagement",
                table: "TeachingLoadTypes",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsTop1000",
                schema: "Scale",
                table: "Institutions",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "ResolutiveAct",
                table: "Documents",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<Guid>(
                name: "FacultyId",
                schema: "Portal",
                table: "SessionRecords",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "Duration",
                schema: "Laurassia",
                table: "VQuestions",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TimePerQuestion",
                schema: "Laurassia",
                table: "VExams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "IpAddress",
                schema: "Laurassia",
                table: "ExamResolutions",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OldGrade",
                schema: "Intranet",
                table: "GradeCorrections",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "NewGrade",
                schema: "Intranet",
                table: "GradeCorrections",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<bool>(
                name: "RequestedByStudent",
                schema: "Intranet",
                table: "GradeCorrections",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "EndTermId",
                schema: "Generals",
                table: "RecordHistories",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StartTermId",
                schema: "Generals",
                table: "RecordHistories",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CareerId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AdmissionTypeId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RecordHistoryId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentUserProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProcedureRequirementId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureFiles",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StartDependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<byte>(
                name: "SystemValidationType",
                schema: "DocumentaryProcedure",
                table: "ProcedureRequirements",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "DocumentaryProcedure",
                table: "ProcedureRequirements",
                nullable: false,
                defaultValue: (byte)2);

            migrationBuilder.AddColumn<Guid>(
                name: "CareerId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FacultyId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ForeignConceptId",
                schema: "Admission",
                table: "SpecialCases",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReinscription",
                schema: "Admission",
                table: "Postulants",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SecondaryEducationSchoolId",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReinscriptionDays",
                schema: "Admission",
                table: "ApplicationTerms",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "ForeignSchoolConceptId",
                schema: "Admission",
                table: "AdmissionTypes",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsCepreAdmissionType",
                schema: "Admission",
                table: "AdmissionTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsExoneratedEnrollment",
                schema: "Admission",
                table: "AdmissionTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsGraduateAdmissionType",
                schema: "Admission",
                table: "AdmissionTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsInternalTransfer",
                schema: "Admission",
                table: "AdmissionTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Schools",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ModularCode = table.Column<string>(nullable: true),
                    LocalCode = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Address = table.Column<string>(nullable: true),
                    DepartmentId = table.Column<Guid>(nullable: false),
                    ProvinceId = table.Column<Guid>(nullable: false),
                    DistrictId = table.Column<Guid>(nullable: false),
                    UbigeoCode = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false),
                    IsSchooled = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schools", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Schools_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "Generals",
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Schools_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalSchema: "Generals",
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Schools_Provinces_ProvinceId",
                        column: x => x.ProvinceId,
                        principalSchema: "Generals",
                        principalTable: "Provinces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProcedureTasks",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ProcedureId = table.Column<Guid>(nullable: false),
                    Type = table.Column<byte>(nullable: false, defaultValue: (byte)1),
                    Description = table.Column<string>(nullable: true),
                    ActivityType = table.Column<byte>(nullable: true),
                    RecordHistoryType = table.Column<byte>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcedureTasks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcedureTasks_Procedures_ProcedureId",
                        column: x => x.ProcedureId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "Procedures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentUserProcedures",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    StudentId = table.Column<Guid>(nullable: false),
                    ActivityType = table.Column<byte>(nullable: false),
                    CareerId = table.Column<Guid>(nullable: true),
                    StudentSectionId = table.Column<Guid>(nullable: true),
                    AcademicProgramId = table.Column<Guid>(nullable: true),
                    CurriculumId = table.Column<Guid>(nullable: true),
                    TermId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentUserProcedures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentUserProcedures_AcademicPrograms_AcademicProgramId",
                        column: x => x.AcademicProgramId,
                        principalSchema: "Generals",
                        principalTable: "AcademicPrograms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentUserProcedures_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentUserProcedures_Curriculums_CurriculumId",
                        column: x => x.CurriculumId,
                        principalSchema: "Enrollment",
                        principalTable: "Curriculums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentUserProcedures_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentUserProcedures_StudentSections_StudentSectionId",
                        column: x => x.StudentSectionId,
                        principalSchema: "Enrollment",
                        principalTable: "StudentSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentUserProcedures_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnrollmentFees",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    AdmissionTypeId = table.Column<Guid>(nullable: false),
                    TermId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnrollmentFees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnrollmentFees_AdmissionTypes_AdmissionTypeId",
                        column: x => x.AdmissionTypeId,
                        principalSchema: "Admission",
                        principalTable: "AdmissionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnrollmentFees_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentEnrollmentFees",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false),
                    ConceptId = table.Column<Guid>(nullable: false),
                    Amount = table.Column<decimal>(nullable: false),
                    TermId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentEnrollmentFees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentEnrollmentFees_Concepts_ConceptId",
                        column: x => x.ConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentEnrollmentFees_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentEnrollmentFees_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SupervisorDepartments",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    AcademicDepartmentId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupervisorDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupervisorDepartments_AcademicDepartments_AcademicDepartmentId",
                        column: x => x.AcademicDepartmentId,
                        principalSchema: "Scale",
                        principalTable: "AcademicDepartments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupervisorDepartments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnrollmentFeeDetails",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    EnrollmentFeeId = table.Column<Guid>(nullable: false),
                    IssueDate = table.Column<DateTime>(nullable: false),
                    DueDate = table.Column<DateTime>(nullable: false),
                    DebtPercentage = table.Column<byte>(nullable: false),
                    WasGenerated = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnrollmentFeeDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnrollmentFeeDetails_EnrollmentFees_EnrollmentFeeId",
                        column: x => x.EnrollmentFeeId,
                        principalSchema: "Enrollment",
                        principalTable: "EnrollmentFees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecordHistories_EndTermId",
                schema: "Generals",
                table: "RecordHistories",
                column: "EndTermId");

            migrationBuilder.CreateIndex(
                name: "IX_RecordHistories_StartTermId",
                schema: "Generals",
                table: "RecordHistories",
                column: "StartTermId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentConcepts_AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                column: "AdmissionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentConcepts_CareerId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_DisapprovedCourseConcepts_AdmissionTypeId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts",
                column: "AdmissionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProcedures_RecordHistoryId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                column: "RecordHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProcedures_StudentUserProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                column: "StudentUserProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProcedureFiles_ProcedureRequirementId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureFiles",
                column: "ProcedureRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_UserInternalProcedures_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures",
                column: "ProcedureFolderId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_DependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                column: "DependencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_StartDependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                column: "StartDependencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Dependencies_CareerId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_Dependencies_FacultyId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_SpecialCases_ForeignConceptId",
                schema: "Admission",
                table: "SpecialCases",
                column: "ForeignConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_Postulants_SecondaryEducationSchoolId",
                schema: "Admission",
                table: "Postulants",
                column: "SecondaryEducationSchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionTypes_ForeignSchoolConceptId",
                schema: "Admission",
                table: "AdmissionTypes",
                column: "ForeignSchoolConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_DepartmentId",
                schema: "Admission",
                table: "Schools",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_DistrictId",
                schema: "Admission",
                table: "Schools",
                column: "DistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Schools_ProvinceId",
                schema: "Admission",
                table: "Schools",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcedureTasks_ProcedureId",
                schema: "DocumentaryProcedure",
                table: "ProcedureTasks",
                column: "ProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUserProcedures_AcademicProgramId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                column: "AcademicProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUserProcedures_CareerId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUserProcedures_CurriculumId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                column: "CurriculumId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUserProcedures_StudentId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUserProcedures_StudentSectionId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                column: "StudentSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUserProcedures_TermId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFeeDetails_EnrollmentFeeId",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails",
                column: "EnrollmentFeeId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFees_AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "AdmissionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFees_TermId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentEnrollmentFees_ConceptId",
                schema: "Enrollment",
                table: "StudentEnrollmentFees",
                column: "ConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentEnrollmentFees_StudentId",
                schema: "Enrollment",
                table: "StudentEnrollmentFees",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentEnrollmentFees_TermId",
                schema: "Enrollment",
                table: "StudentEnrollmentFees",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorDepartments_AcademicDepartmentId",
                schema: "Laurassia",
                table: "SupervisorDepartments",
                column: "AcademicDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorDepartments_UserId",
                schema: "Laurassia",
                table: "SupervisorDepartments",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionTypes_Concepts_ForeignSchoolConceptId",
                schema: "Admission",
                table: "AdmissionTypes",
                column: "ForeignSchoolConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Postulants_Schools_SecondaryEducationSchoolId",
                schema: "Admission",
                table: "Postulants",
                column: "SecondaryEducationSchoolId",
                principalSchema: "Admission",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SpecialCases_Concepts_ForeignConceptId",
                schema: "Admission",
                table: "SpecialCases",
                column: "ForeignConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencies_Careers_CareerId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencies_Faculties_FacultyId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "FacultyId",
                principalSchema: "Enrollment",
                principalTable: "Faculties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Procedures_Dependencies_DependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                column: "DependencyId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "Dependencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Procedures_Dependencies_StartDependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                column: "StartDependencyId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "Dependencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserInternalProcedures_ProcedureFolders_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures",
                column: "ProcedureFolderId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "ProcedureFolders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProcedureFiles_ProcedureRequirements_ProcedureRequirementId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureFiles",
                column: "ProcedureRequirementId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "ProcedureRequirements",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProcedures_RecordHistories_RecordHistoryId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                column: "RecordHistoryId",
                principalSchema: "Generals",
                principalTable: "RecordHistories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProcedures_StudentUserProcedures_StudentUserProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                column: "StudentUserProcedureId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "StudentUserProcedures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DisapprovedCourseConcepts_AdmissionTypes_AdmissionTypeId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts",
                column: "AdmissionTypeId",
                principalSchema: "Admission",
                principalTable: "AdmissionTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentConcepts_AdmissionTypes_AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                column: "AdmissionTypeId",
                principalSchema: "Admission",
                principalTable: "AdmissionTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentConcepts_Careers_CareerId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RecordHistories_Terms_EndTermId",
                schema: "Generals",
                table: "RecordHistories",
                column: "EndTermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RecordHistories_Terms_StartTermId",
                schema: "Generals",
                table: "RecordHistories",
                column: "StartTermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionTypes_Concepts_ForeignSchoolConceptId",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_Postulants_Schools_SecondaryEducationSchoolId",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropForeignKey(
                name: "FK_SpecialCases_Concepts_ForeignConceptId",
                schema: "Admission",
                table: "SpecialCases");

            migrationBuilder.DropForeignKey(
                name: "FK_Dependencies_Careers_CareerId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropForeignKey(
                name: "FK_Dependencies_Faculties_FacultyId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropForeignKey(
                name: "FK_Procedures_Dependencies_DependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropForeignKey(
                name: "FK_Procedures_Dependencies_StartDependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropForeignKey(
                name: "FK_UserInternalProcedures_ProcedureFolders_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProcedureFiles_ProcedureRequirements_ProcedureRequirementId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProcedures_RecordHistories_RecordHistoryId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProcedures_StudentUserProcedures_StudentUserProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropForeignKey(
                name: "FK_DisapprovedCourseConcepts_AdmissionTypes_AdmissionTypeId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentConcepts_AdmissionTypes_AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentConcepts_Careers_CareerId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordHistories_Terms_EndTermId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordHistories_Terms_StartTermId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropTable(
                name: "Schools",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "ProcedureTasks",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropTable(
                name: "StudentUserProcedures",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropTable(
                name: "EnrollmentFeeDetails",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "StudentEnrollmentFees",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "SupervisorDepartments",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "EnrollmentFees",
                schema: "Enrollment");

            migrationBuilder.DropIndex(
                name: "IX_RecordHistories_EndTermId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropIndex(
                name: "IX_RecordHistories_StartTermId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentConcepts_AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentConcepts_CareerId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropIndex(
                name: "IX_DisapprovedCourseConcepts_AdmissionTypeId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts");

            migrationBuilder.DropIndex(
                name: "IX_UserProcedures_RecordHistoryId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropIndex(
                name: "IX_UserProcedures_StudentUserProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropIndex(
                name: "IX_UserProcedureFiles_ProcedureRequirementId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureFiles");

            migrationBuilder.DropIndex(
                name: "IX_UserInternalProcedures_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures");

            migrationBuilder.DropIndex(
                name: "IX_Procedures_DependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropIndex(
                name: "IX_Procedures_StartDependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropIndex(
                name: "IX_Dependencies_CareerId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropIndex(
                name: "IX_Dependencies_FacultyId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropIndex(
                name: "IX_SpecialCases_ForeignConceptId",
                schema: "Admission",
                table: "SpecialCases");

            migrationBuilder.DropIndex(
                name: "IX_Postulants_SecondaryEducationSchoolId",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionTypes_ForeignSchoolConceptId",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.DropColumn(
                name: "Enabled",
                schema: "TeachingManagement",
                table: "TeachingLoadTypes");

            migrationBuilder.DropColumn(
                name: "IsTop1000",
                schema: "Scale",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "ResolutiveAct",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "FacultyId",
                schema: "Portal",
                table: "SessionRecords");

            migrationBuilder.DropColumn(
                name: "Duration",
                schema: "Laurassia",
                table: "VQuestions");

            migrationBuilder.DropColumn(
                name: "TimePerQuestion",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "IpAddress",
                schema: "Laurassia",
                table: "ExamResolutions");

            migrationBuilder.DropColumn(
                name: "RequestedByStudent",
                schema: "Intranet",
                table: "GradeCorrections");

            migrationBuilder.DropColumn(
                name: "EndTermId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "StartTermId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropColumn(
                name: "CareerId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropColumn(
                name: "AdmissionTypeId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts");

            migrationBuilder.DropColumn(
                name: "DueDate",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "RecordHistoryId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropColumn(
                name: "StudentUserProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropColumn(
                name: "ProcedureRequirementId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureFiles");

            migrationBuilder.DropColumn(
                name: "ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures");

            migrationBuilder.DropColumn(
                name: "DependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "StartDependencyId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "SystemValidationType",
                schema: "DocumentaryProcedure",
                table: "ProcedureRequirements");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "DocumentaryProcedure",
                table: "ProcedureRequirements");

            migrationBuilder.DropColumn(
                name: "CareerId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "FacultyId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "ForeignConceptId",
                schema: "Admission",
                table: "SpecialCases");

            migrationBuilder.DropColumn(
                name: "IsReinscription",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "SecondaryEducationSchoolId",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "ReinscriptionDays",
                schema: "Admission",
                table: "ApplicationTerms");

            migrationBuilder.DropColumn(
                name: "ForeignSchoolConceptId",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.DropColumn(
                name: "IsCepreAdmissionType",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.DropColumn(
                name: "IsExoneratedEnrollment",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.DropColumn(
                name: "IsGraduateAdmissionType",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.DropColumn(
                name: "IsInternalTransfer",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                schema: "Laurassia",
                table: "VExamStudents",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Flag",
                schema: "Laurassia",
                table: "VExamStudents",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "QualificationDate",
                schema: "Laurassia",
                table: "VExamStudents",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "QualificationTeacherId",
                schema: "Laurassia",
                table: "VExamStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "OldGrade",
                schema: "Intranet",
                table: "GradeCorrections",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "NewGrade",
                schema: "Intranet",
                table: "GradeCorrections",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EndTerm",
                schema: "Generals",
                table: "RecordHistories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StartTerm",
                schema: "Generals",
                table: "RecordHistories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserProcedureId",
                schema: "Generals",
                table: "RecordHistories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsForGraduatedStudents",
                schema: "Admission",
                table: "AdmissionTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "PaymentConceptStatuses",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaymentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    StudentSectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentConceptStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentConceptStatuses_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecordHistories_UserProcedureId",
                schema: "Generals",
                table: "RecordHistories",
                column: "UserProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_ProcedureFolderId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                column: "ProcedureFolderId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentConceptStatuses_PaymentId",
                schema: "EconomicManagement",
                table: "PaymentConceptStatuses",
                column: "PaymentId");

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
                name: "FK_RecordHistories_UserProcedures_UserProcedureId",
                schema: "Generals",
                table: "RecordHistories",
                column: "UserProcedureId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "UserProcedures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
