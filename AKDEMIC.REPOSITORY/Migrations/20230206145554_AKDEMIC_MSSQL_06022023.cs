using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_06022023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EvaluationReports_DeferredExams_DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularCourseGroupAssistances_ExtracurricularCourseGroups_ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularCourseGroupAssistanceStudents_ExtracurricularCourseGroupAssistances_ExtracurricularCourseGroupAssistanceId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularCourseGroupAssistanceStudents_Students_StudentId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularCourseGroupStudents_ExtracurricularCourseGroups_ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_FormationCourses_Careers_CareerId",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_PreuniversitaryPostulants_Departments_SecondaryEducationDepartmentId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropForeignKey(
                name: "FK_PreuniversitaryPostulants_Districts_SecondaryEducationDistrictId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropForeignKey(
                name: "FK_PreuniversitaryPostulants_Provinces_SecondaryEducationProvinceId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropForeignKey(
                name: "FK_EvaluationProjects_Careers_CareerId",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_EvaluationProjects_EvaluationProjectRubrics_AdvanceRubricId",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_EvaluationProjects_EvaluationProjectRubrics_FinalRubricId",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_Sections_AspNetUsers_ApplicationUserId",
                schema: "Enrollment",
                table: "Sections");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropTable(
                name: "Applications",
                schema: "OpenId");

            migrationBuilder.DropTable(
                name: "ApplicationUserAuthorized",
                schema: "OpenId");

            migrationBuilder.DropTable(
                name: "OpenIddictScopes",
                schema: "OpenId");

            migrationBuilder.DropTable(
                name: "OpenIddictTokens",
                schema: "OpenId");

            migrationBuilder.DropTable(
                name: "ProjectItemScores",
                schema: "Evaluation");

            migrationBuilder.DropTable(
                name: "OpenIddictAuthorization");

            migrationBuilder.DropTable(
                name: "ProjectRubricItems",
                schema: "Evaluation");

            migrationBuilder.DropTable(
                name: "OpenIddictApplications",
                schema: "OpenId");

            migrationBuilder.DropTable(
                name: "ProjectRubrics",
                schema: "Evaluation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentPortfolios",
                schema: "Intranet",
                table: "StudentPortfolios");

            migrationBuilder.DropIndex(
                name: "IX_Sections_ApplicationUserId",
                schema: "Enrollment",
                table: "Sections");

            migrationBuilder.DropIndex(
                name: "IX_EvaluationProjects_AdvanceRubricId",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropIndex(
                name: "IX_PreuniversitaryPostulants_SecondaryEducationDepartmentId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropIndex(
                name: "IX_PreuniversitaryPostulants_SecondaryEducationDistrictId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropIndex(
                name: "IX_FormationCourses_CareerId",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ExtracurricularCourseGroupAssistanceStudents",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularCourseGroupAssistanceStudents_ExtracurricularCourseGroupAssistanceId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularCourseGroupAssistances_ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances");

            migrationBuilder.DropIndex(
                name: "IX_EvaluationReports_DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Intranet",
                table: "StudentPortfolios");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                schema: "Enrollment",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "AdvanceRubricId",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Childrens",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "DNI",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "HasOtherSuperiorEducation",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "HasTwoSuperiorEducations",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "SecondaryEducationDepartmentId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "SecondaryEducationDistrictId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "SuperiorEducationEnds1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "SuperiorEducationFinished1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "SuperiorEducationFinished2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "SuperiorEducationStarts1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "SuperiorEducationStarts2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "WorkingCurrently",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents");

            migrationBuilder.DropColumn(
                name: "ExtracurricularCourseGroupAssistanceId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents");

            migrationBuilder.DropColumn(
                name: "ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "AcademicExchange",
                table: "AcademicAgreementTypes");

            migrationBuilder.RenameColumn(
                name: "FinalRubricId",
                schema: "Evaluation",
                table: "Projects",
                newName: "ProjectConfigurationId");

            migrationBuilder.RenameIndex(
                name: "IX_EvaluationProjects_FinalRubricId",
                schema: "Evaluation",
                table: "Projects",
                newName: "IX_EvaluationProjects_ProjectConfigurationId");

            migrationBuilder.RenameColumn(
                name: "SuperiorEducationObtainedDegree2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "ZoneType");

            migrationBuilder.RenameColumn(
                name: "SuperiorEducationObtainedDegree1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "Zone");

            migrationBuilder.RenameColumn(
                name: "SuperiorEducationInstitution2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "WebCode");

            migrationBuilder.RenameColumn(
                name: "SuperiorEducationInstitution1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SecondLanguage");

            migrationBuilder.RenameColumn(
                name: "SuperiorEducationEnds2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "PaymentDate");

            migrationBuilder.RenameColumn(
                name: "SuperiorEducationCareer2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "RoadType");

            migrationBuilder.RenameColumn(
                name: "SuperiorEducationCareer1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "Road");

            migrationBuilder.RenameColumn(
                name: "SecondaryEducationProvinceId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SecondaryEducationSchoolId");

            migrationBuilder.RenameColumn(
                name: "RepresentativeOcupation",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "RepresentativeDocument");

            migrationBuilder.RenameColumn(
                name: "RepresentativeBusiness",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "RepresentativeCellphone");

            migrationBuilder.RenameColumn(
                name: "Phone2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "RepresentativeAddress");

            migrationBuilder.RenameColumn(
                name: "Phone1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "Preparation");

            migrationBuilder.RenameColumn(
                name: "Occupation",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "Postulation");

            migrationBuilder.RenameColumn(
                name: "EmploymentStatus",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "PostulantSituation");

            migrationBuilder.RenameColumn(
                name: "Business",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "Phone");

            migrationBuilder.RenameIndex(
                name: "IX_PreuniversitaryPostulants_SecondaryEducationProvinceId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "IX_PreuniversitaryPostulants_SecondaryEducationSchoolId");

            migrationBuilder.RenameColumn(
                name: "CareerId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                newName: "EntityId");

            migrationBuilder.RenameColumn(
                name: "ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupStudents",
                newName: "GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_ExtracurricularCourseGroupStudents_ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupStudents",
                newName: "IX_ExtracurricularCourseGroupStudents_GroupId");

            migrationBuilder.RenameColumn(
                name: "StudentId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                newName: "GroupAssistanceId");

            migrationBuilder.RenameColumn(
                name: "AssistanceId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                newName: "GroupStudentId");

            migrationBuilder.RenameIndex(
                name: "IX_ExtracurricularCourseGroupAssistanceStudents_StudentId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                newName: "IX_ExtracurricularCourseGroupAssistanceStudents_GroupAssistanceId");

            migrationBuilder.RenameColumn(
                name: "DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports",
                newName: "EntityId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_NormalizedUserName",
                table: "AspNetUsers",
                newName: "UserNameIndex");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_NormalizedEmail",
                table: "AspNetUsers",
                newName: "EmailIndex");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoles_NormalizedName",
                table: "AspNetRoles",
                newName: "RoleNameIndex");

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                type: "nvarchar(900)",
                maxLength: 900,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                type: "nvarchar(900)",
                maxLength: 900,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                type: "nvarchar(900)",
                maxLength: 900,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                type: "nvarchar(900)",
                maxLength: 900,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                type: "nvarchar(900)",
                maxLength: 900,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                type: "nvarchar(900)",
                maxLength: 900,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                type: "nvarchar(900)",
                maxLength: 900,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "Year",
                schema: "Portal",
                table: "TransparencyResearchProjects",
                type: "int",
                nullable: false,
                defaultValue: 2023,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 2022);

            migrationBuilder.AddColumn<byte>(
                name: "Benefit",
                schema: "Generals",
                table: "Students",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "Condition",
                schema: "Generals",
                table: "Students",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<byte>(
                name: "InitialBenefit",
                schema: "Generals",
                table: "Students",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "MoodleId",
                schema: "Generals",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentCategoryId",
                schema: "Generals",
                table: "Students",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentPortfolioTypeId",
                schema: "Intranet",
                table: "StudentPortfolios",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "TypeParentIllness",
                schema: "Intranet",
                table: "StudentInformations",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "StudentInformations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "StudentInformations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentId",
                schema: "Intranet",
                table: "StudentInformations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "StudentInformations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "StudentInformations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MoodleId",
                schema: "Enrollment",
                table: "Sections",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PerformanceEvaluationId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CareerId",
                schema: "Evaluation",
                table: "Projects",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "Correlative",
                schema: "Evaluation",
                table: "Projects",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Goal",
                schema: "Evaluation",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsTeacher",
                schema: "Evaluation",
                table: "ProjectMembers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "EnabledEndDate",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EnabledStartDate",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaternalSurname",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "AddressReference",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdmissionType",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cellphone1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Cellphone2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Document",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NativeLanguage",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PaymentAmount",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PaymentConcept",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentInvoice",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentType",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PreuniversitaryChannelId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "FingerprintPicture",
                schema: "Admission",
                table: "Postulants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "ElectronicDocumentType",
                schema: "Intranet",
                table: "Invoices",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AdviserSuggestionId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ApprovedCriteriaWorkplaceAssessment",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EnabledToGenerateConstancy",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WorkplaceAssessmentFile",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "InstitutionType",
                schema: "Scale",
                table: "Institutions",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<bool>(
                name: "NotTaken",
                schema: "Intranet",
                table: "GradeCorrections",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "FormationCourseTypes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "FormationCourseTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "FormationCourseTypes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "FormationCourseTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CourseAreaId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrganizerEntity",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationCourseExhibitors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationCourseExhibitors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationCourseExhibitors",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationCourseExhibitors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationActivityTypes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationActivityTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationActivityTypes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationActivityTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationActivities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationActivities",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationActivities",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GradePublicationDate",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularCourses",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastReportGeneratedDate",
                schema: "Intranet",
                table: "EvaluationReports",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<DateTime>(
                name: "LastGradePublishedDate",
                schema: "Intranet",
                table: "EvaluationReports",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ConceptToReplaceId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Condition",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentConditionId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GradePublicationDate",
                schema: "Intranet",
                table: "DeferredExamStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurricularDesignFile",
                schema: "Enrollment",
                table: "Curriculums",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DependencyId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InternshipCoordinatorId",
                schema: "Generals",
                table: "Careers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DaysPerWeek",
                schema: "Cafeteria",
                table: "CafeteriaServiceTerms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "WeeksPerTerm",
                schema: "Cafeteria",
                table: "CafeteriaServiceTerms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Seat",
                schema: "Admission",
                table: "AdmissionExamClassroomPostulants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte>(
                name: "StudentCondition",
                schema: "Intranet",
                table: "AcademicSummaries",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<Guid>(
                name: "AgreementTypeId",
                schema: "AcademicExchange",
                table: "AcademicAgreementTypes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "AcademicExchange",
                table: "AcademicAgreements",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentPortfolios",
                schema: "Intranet",
                table: "StudentPortfolios",
                columns: new[] { "StudentId", "StudentPortfolioTypeId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExtracurricularCourseGroupAssistanceStudents",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                columns: new[] { "GroupStudentId", "GroupAssistanceId" });

            migrationBuilder.CreateTable(
                name: "AgreementTypes",
                schema: "AcademicExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgreementTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CafobeRequests",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Observation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedResolutionUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupportAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DirectorRequestUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentaryProcedureVoucherUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnrollmentFormUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastTermHistoriesUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DniUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConstancyHigherFifthUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeritChartHigherFifthUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BabyBirhtCertificateUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BabyControlCardUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MedicalRecordUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TreatmentRecordUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeathCertificateUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentBirthCertificateUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OpthicalMedicalDiagnosticUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OpthicalProformUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EventInvitationUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentHealthInsuranceUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentSportParticipationUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafobeRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CafobeRequests_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CafobeRequests_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComplaintFiles",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ComplaintId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComplaintFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComplaintFiles_Complaints_ComplaintId",
                        column: x => x.ComplaintId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "Complaints",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CorrectionExams",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassroomId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FileResolution = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CorrectionExams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CorrectionExams_Classrooms_ClassroomId",
                        column: x => x.ClassroomId,
                        principalSchema: "Enrollment",
                        principalTable: "Classrooms",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CorrectionExams_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectionExams_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId");
                    table.ForeignKey(
                        name: "FK_CorrectionExams_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DocumentFormats",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<byte>(type: "tinyint", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentFormats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalLinks",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalLinks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExtracurricularAreas",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtracurricularAreas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FormationCourseAreas",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationCourseAreas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InstitutionalStrategicPlans",
                schema: "ComputersManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstitutionalStrategicPlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentCategories",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntrantEnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UnbeatenEnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SpecialEnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExtemporaneousEnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_EnrollmentConceptId",
                        column: x => x.EnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_EntrantEnrollmentConceptId",
                        column: x => x.EntrantEnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_ExtemporaneousEnrollmentConceptId",
                        column: x => x.ExtemporaneousEnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_SpecialEnrollmentConceptId",
                        column: x => x.SpecialEnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_UnbeatenEnrollmentConceptId",
                        column: x => x.UnbeatenEnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PerformanceEvaluationRatingScales",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaxScore = table.Column<byte>(type: "tinyint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Value = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PerformanceEvaluationRatingScales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreuniversitaryChannels",
                schema: "Preuniversitary",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreuniversitaryChannels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectConfigurations",
                schema: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FirstReportEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SecondReportEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastReportEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectConfigurations_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjectReports",
                schema: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    Approved = table.Column<byte>(type: "tinyint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectReports_EvaluationProjects_ProjectId",
                        column: x => x.ProjectId,
                        principalSchema: "Evaluation",
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentBenefits",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_studentBenefits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentConditions",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentConditions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentGradeChangeHistories",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcademicHistoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ResolutionFile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentGradeChangeHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentGradeChangeHistories_AcademicHistories_AcademicHistoryId",
                        column: x => x.AcademicHistoryId,
                        principalSchema: "Intranet",
                        principalTable: "AcademicHistories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentGradeChangeHistories_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentPortfolioTypes",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DependencyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Type = table.Column<byte>(type: "tinyint", nullable: false, defaultValue: (byte)1),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentPortfolioTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentPortfolioTypes_Dependencies_DependencyId",
                        column: x => x.DependencyId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "Dependencies",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StudentUserProcedureDetails",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentSectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    StudentUserProcedureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentUserProcedureDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentUserProcedureDetails_StudentSections_StudentSectionId",
                        column: x => x.StudentSectionId,
                        principalSchema: "Enrollment",
                        principalTable: "StudentSections",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentUserProcedureDetails_StudentUserProcedures_StudentUserProcedureId",
                        column: x => x.StudentUserProcedureId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "StudentUserProcedures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SustainableDevelopmentGoals",
                schema: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SustainableDevelopmentGoals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeacherPortfolios",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Folder = table.Column<byte>(type: "tinyint", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherPortfolios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherPortfolios_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "WelfareAlerts",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    RegisterDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Commentary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WelfareAlerts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WelfareAlerts_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CafobeRequestDetails",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    CafobeRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Comentary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileDetailUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegisterDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CafobeRequestDetails", x => x.CafobeRequestId);
                    table.ForeignKey(
                        name: "FK_CafobeRequestDetails_CafobeRequests_CafobeRequestId",
                        column: x => x.CafobeRequestId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "CafobeRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CorrectionExamStudents",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CorrectionExamId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GradePublicationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    Grade = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CorrectionExamStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CorrectionExamStudents_CorrectionExams_CorrectionExamId",
                        column: x => x.CorrectionExamId,
                        principalSchema: "Intranet",
                        principalTable: "CorrectionExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectionExamStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProjectSustainableDevelopmentGoals",
                schema: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SustainableDevelopmentGoalId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProjectSustainableDevelopmentGoals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProjectSustainableDevelopmentGoals_EvaluationProjects_ProjectId",
                        column: x => x.ProjectId,
                        principalSchema: "Evaluation",
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProjectSustainableDevelopmentGoals_SustainableDevelopmentGoals_SustainableDevelopmentGoalId",
                        column: x => x.SustainableDevelopmentGoalId,
                        principalSchema: "Evaluation",
                        principalTable: "SustainableDevelopmentGoals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_PaymentCategoryId",
                schema: "Generals",
                table: "Students",
                column: "PaymentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentPortfolios_StudentPortfolioTypeId",
                schema: "Intranet",
                table: "StudentPortfolios",
                column: "StudentPortfolioTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentInformations_StudentId",
                schema: "Intranet",
                table: "StudentInformations",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ScaleExtraPerformanceEvaluationFields_PerformanceEvaluationId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields",
                column: "PerformanceEvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryPostulants_PreuniversitaryChannelId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                column: "PreuniversitaryChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_InternshipValidationRequests_AdviserSuggestionId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                column: "AdviserSuggestionId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationCourses_CourseAreaId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                column: "CourseAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularCourses_ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularCourses",
                column: "ExtracurricularAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularCourseGroups_TermId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularCourseGroupAssistances_GroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularActivities_ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                column: "ExtracurricularAreaId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularActivities_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentConcepts_ConceptToReplaceId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                column: "ConceptToReplaceId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentConcepts_StudentConditionId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                column: "StudentConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_DisapprovedCourseConcepts_PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts",
                column: "PaymentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_DependencyId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "DependencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Careers_InternshipCoordinatorId",
                schema: "Generals",
                table: "Careers",
                column: "InternshipCoordinatorId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicAgreementTypes_AgreementTypeId",
                schema: "AcademicExchange",
                table: "AcademicAgreementTypes",
                column: "AgreementTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CafobeRequests_StudentId",
                schema: "InstitutionalWelfare",
                table: "CafobeRequests",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_CafobeRequests_TermId",
                schema: "InstitutionalWelfare",
                table: "CafobeRequests",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_ComplaintFiles_ComplaintId",
                schema: "DocumentaryProcedure",
                table: "ComplaintFiles",
                column: "ComplaintId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectionExams_ClassroomId",
                schema: "Intranet",
                table: "CorrectionExams",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectionExams_SectionId",
                schema: "Intranet",
                table: "CorrectionExams",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectionExams_TeacherId",
                schema: "Intranet",
                table: "CorrectionExams",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectionExams_TermId",
                schema: "Intranet",
                table: "CorrectionExams",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectionExamStudents_CorrectionExamId",
                schema: "Intranet",
                table: "CorrectionExamStudents",
                column: "CorrectionExamId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectionExamStudents_StudentId",
                schema: "Intranet",
                table: "CorrectionExamStudents",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_EnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "EnrollmentConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_EntrantEnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "EntrantEnrollmentConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_ExtemporaneousEnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "ExtemporaneousEnrollmentConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_SpecialEnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "SpecialEnrollmentConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_UnbeatenEnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "UnbeatenEnrollmentConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectConfigurations_TermId",
                schema: "Evaluation",
                table: "ProjectConfigurations",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectReports_ProjectId",
                schema: "Evaluation",
                table: "ProjectReports",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectSustainableDevelopmentGoals_ProjectId",
                schema: "Evaluation",
                table: "ProjectSustainableDevelopmentGoals",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ProjectSustainableDevelopmentGoals_SustainableDevelopmentGoalId",
                schema: "Evaluation",
                table: "ProjectSustainableDevelopmentGoals",
                column: "SustainableDevelopmentGoalId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentGradeChangeHistories_AcademicHistoryId",
                schema: "Intranet",
                table: "StudentGradeChangeHistories",
                column: "AcademicHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentGradeChangeHistories_StudentId",
                schema: "Intranet",
                table: "StudentGradeChangeHistories",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentPortfolioTypes_DependencyId",
                schema: "Intranet",
                table: "StudentPortfolioTypes",
                column: "DependencyId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUserProcedureDetails_StudentSectionId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedureDetails",
                column: "StudentSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentUserProcedureDetails_StudentUserProcedureId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedureDetails",
                column: "StudentUserProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherPortfolios_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherPortfolios",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_WelfareAlerts_UserId",
                schema: "InstitutionalWelfare",
                table: "WelfareAlerts",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicAgreementTypes_AgreementTypes_AgreementTypeId",
                schema: "AcademicExchange",
                table: "AcademicAgreementTypes",
                column: "AgreementTypeId",
                principalSchema: "AcademicExchange",
                principalTable: "AgreementTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Careers_AspNetUsers_InternshipCoordinatorId",
                schema: "Generals",
                table: "Careers",
                column: "InternshipCoordinatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Dependencies_DependencyId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "DependencyId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "Dependencies",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DisapprovedCourseConcepts_PaymentCategories_PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts",
                column: "PaymentCategoryId",
                principalSchema: "EconomicManagement",
                principalTable: "PaymentCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentConcepts_Concepts_ConceptToReplaceId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                column: "ConceptToReplaceId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentConcepts_StudentConditions_StudentConditionId",
                schema: "Enrollment",
                table: "EnrollmentConcepts",
                column: "StudentConditionId",
                principalSchema: "Generals",
                principalTable: "StudentConditions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularActivities_ExtracurricularAreas_ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                column: "ExtracurricularAreaId",
                principalSchema: "Intranet",
                principalTable: "ExtracurricularAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularActivities_Terms_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularCourseGroupAssistances_ExtracurricularCourseGroups_GroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances",
                column: "GroupId",
                principalSchema: "Intranet",
                principalTable: "ExtracurricularCourseGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GroupAssistance",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                column: "GroupAssistanceId",
                principalSchema: "Intranet",
                principalTable: "ExtracurricularCourseGroupAssistances",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GroupStudent",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                column: "GroupStudentId",
                principalSchema: "Intranet",
                principalTable: "ExtracurricularCourseGroupStudents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularCourseGroups_Terms_TermId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularCourseGroupStudents_ExtracurricularCourseGroups_GroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupStudents",
                column: "GroupId",
                principalSchema: "Intranet",
                principalTable: "ExtracurricularCourseGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularCourses_ExtracurricularAreas_ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularCourses",
                column: "ExtracurricularAreaId",
                principalSchema: "Intranet",
                principalTable: "ExtracurricularAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FormationCourses_FormationCourseAreas_CourseAreaId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                column: "CourseAreaId",
                principalSchema: "ContinuingEducation",
                principalTable: "FormationCourseAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InternshipValidationRequests_AspNetUsers_AdviserSuggestionId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                column: "AdviserSuggestionId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PreuniversitaryPostulants_PreuniversitaryChannels_PreuniversitaryChannelId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                column: "PreuniversitaryChannelId",
                principalSchema: "Preuniversitary",
                principalTable: "PreuniversitaryChannels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PreuniversitaryPostulants_Schools_SecondaryEducationSchoolId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                column: "SecondaryEducationSchoolId",
                principalSchema: "Admission",
                principalTable: "Schools",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EvaluationProjects_Careers_CareerId",
                schema: "Evaluation",
                table: "Projects",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EvaluationProjects_ProjectConfigurations_ProjectConfigurationId",
                schema: "Evaluation",
                table: "Projects",
                column: "ProjectConfigurationId",
                principalSchema: "Evaluation",
                principalTable: "ProjectConfigurations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ScaleExtraPerformanceEvaluationFields_PerformanceEvaluations_PerformanceEvaluationId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields",
                column: "PerformanceEvaluationId",
                principalSchema: "TeachingManagement",
                principalTable: "PerformanceEvaluations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentInformations_Students_StudentId",
                schema: "Intranet",
                table: "StudentInformations",
                column: "StudentId",
                principalSchema: "Generals",
                principalTable: "Students",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentPortfolios_StudentPortfolioTypes_StudentPortfolioTypeId",
                schema: "Intranet",
                table: "StudentPortfolios",
                column: "StudentPortfolioTypeId",
                principalSchema: "Intranet",
                principalTable: "StudentPortfolioTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_PaymentCategories_PaymentCategoryId",
                schema: "Generals",
                table: "Students",
                column: "PaymentCategoryId",
                principalSchema: "EconomicManagement",
                principalTable: "PaymentCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutoringMessages",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicAgreementTypes_AgreementTypes_AgreementTypeId",
                schema: "AcademicExchange",
                table: "AcademicAgreementTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_Careers_AspNetUsers_InternshipCoordinatorId",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Dependencies_DependencyId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_DisapprovedCourseConcepts_PaymentCategories_PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentConcepts_Concepts_ConceptToReplaceId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentConcepts_StudentConditions_StudentConditionId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularActivities_ExtracurricularAreas_ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularActivities_Terms_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularCourseGroupAssistances_ExtracurricularCourseGroups_GroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupAssistance",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_GroupStudent",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularCourseGroups_Terms_TermId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularCourseGroupStudents_ExtracurricularCourseGroups_GroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtracurricularCourses_ExtracurricularAreas_ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_FormationCourses_FormationCourseAreas_CourseAreaId",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_InternshipValidationRequests_AspNetUsers_AdviserSuggestionId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_PreuniversitaryPostulants_PreuniversitaryChannels_PreuniversitaryChannelId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropForeignKey(
                name: "FK_PreuniversitaryPostulants_Schools_SecondaryEducationSchoolId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropForeignKey(
                name: "FK_EvaluationProjects_Careers_CareerId",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_EvaluationProjects_ProjectConfigurations_ProjectConfigurationId",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropForeignKey(
                name: "FK_ScaleExtraPerformanceEvaluationFields_PerformanceEvaluations_PerformanceEvaluationId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentInformations_Students_StudentId",
                schema: "Intranet",
                table: "StudentInformations");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentPortfolios_StudentPortfolioTypes_StudentPortfolioTypeId",
                schema: "Intranet",
                table: "StudentPortfolios");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_PaymentCategories_PaymentCategoryId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropTable(
                name: "AgreementTypes",
                schema: "AcademicExchange");

            migrationBuilder.DropTable(
                name: "CafobeRequestDetails",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "ComplaintFiles",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropTable(
                name: "CorrectionExamStudents",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "DocumentFormats",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "ExternalLinks",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "ExtracurricularAreas",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "FormationCourseAreas",
                schema: "ContinuingEducation");

            migrationBuilder.DropTable(
                name: "InstitutionalStrategicPlans",
                schema: "ComputersManagement");

            migrationBuilder.DropTable(
                name: "PaymentCategories",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "PerformanceEvaluationRatingScales",
                schema: "TeachingManagement");

            migrationBuilder.DropTable(
                name: "PreuniversitaryChannels",
                schema: "Preuniversitary");

            migrationBuilder.DropTable(
                name: "ProjectConfigurations",
                schema: "Evaluation");

            migrationBuilder.DropTable(
                name: "ProjectReports",
                schema: "Evaluation");

            migrationBuilder.DropTable(
                name: "ProjectSustainableDevelopmentGoals",
                schema: "Evaluation");

            migrationBuilder.DropTable(
                name: "StudentBenefits",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "StudentConditions",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "StudentGradeChangeHistories",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "StudentPortfolioTypes",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "StudentUserProcedureDetails",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropTable(
                name: "TeacherPortfolios",
                schema: "TeachingManagement");

            migrationBuilder.DropTable(
                name: "WelfareAlerts",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "CafobeRequests",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "CorrectionExams",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "SustainableDevelopmentGoals",
                schema: "Evaluation");

            migrationBuilder.DropIndex(
                name: "IX_Students_PaymentCategoryId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentPortfolios",
                schema: "Intranet",
                table: "StudentPortfolios");

            migrationBuilder.DropIndex(
                name: "IX_StudentPortfolios_StudentPortfolioTypeId",
                schema: "Intranet",
                table: "StudentPortfolios");

            migrationBuilder.DropIndex(
                name: "IX_StudentInformations_StudentId",
                schema: "Intranet",
                table: "StudentInformations");

            migrationBuilder.DropIndex(
                name: "IX_ScaleExtraPerformanceEvaluationFields_PerformanceEvaluationId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields");

            migrationBuilder.DropIndex(
                name: "IX_PreuniversitaryPostulants_PreuniversitaryChannelId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropIndex(
                name: "IX_InternshipValidationRequests_AdviserSuggestionId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests");

            migrationBuilder.DropIndex(
                name: "IX_FormationCourses_CourseAreaId",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularCourses_ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularCourses");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularCourseGroups_TermId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ExtracurricularCourseGroupAssistanceStudents",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularCourseGroupAssistances_GroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularActivities_ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropIndex(
                name: "IX_ExtracurricularActivities_TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentConcepts_ConceptToReplaceId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentConcepts_StudentConditionId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropIndex(
                name: "IX_DisapprovedCourseConcepts_PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_DependencyId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropIndex(
                name: "IX_Careers_InternshipCoordinatorId",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropIndex(
                name: "IX_AcademicAgreementTypes_AgreementTypeId",
                schema: "AcademicExchange",
                table: "AcademicAgreementTypes");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropColumn(
                name: "Benefit",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "Condition",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "InitialBenefit",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "MoodleId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "PaymentCategoryId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "StudentPortfolioTypeId",
                schema: "Intranet",
                table: "StudentPortfolios");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "StudentInformations");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "StudentInformations");

            migrationBuilder.DropColumn(
                name: "StudentId",
                schema: "Intranet",
                table: "StudentInformations");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "StudentInformations");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "StudentInformations");

            migrationBuilder.DropColumn(
                name: "MoodleId",
                schema: "Enrollment",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "PerformanceEvaluationId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields");

            migrationBuilder.DropColumn(
                name: "Correlative",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "Goal",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "IsTeacher",
                schema: "Evaluation",
                table: "ProjectMembers");

            migrationBuilder.DropColumn(
                name: "EnabledEndDate",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "EnabledStartDate",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "AddressReference",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "AdmissionType",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "Cellphone1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "Cellphone2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "Document",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "FullName",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "NativeLanguage",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "PaymentAmount",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "PaymentConcept",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "PaymentInvoice",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "PaymentType",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "PreuniversitaryChannelId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "FingerprintPicture",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "ElectronicDocumentType",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "AdviserSuggestionId",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests");

            migrationBuilder.DropColumn(
                name: "ApprovedCriteriaWorkplaceAssessment",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests");

            migrationBuilder.DropColumn(
                name: "EnabledToGenerateConstancy",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests");

            migrationBuilder.DropColumn(
                name: "WorkplaceAssessmentFile",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests");

            migrationBuilder.DropColumn(
                name: "InstitutionType",
                schema: "Scale",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "NotTaken",
                schema: "Intranet",
                table: "GradeCorrections");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationRegisterCourses");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "FormationCourseTypes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "FormationCourseTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "FormationCourseTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "FormationCourseTypes");

            migrationBuilder.DropColumn(
                name: "CourseAreaId",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "OrganizerEntity",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationCourseExhibitors");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationCourseExhibitors");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationCourseExhibitors");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationCourseExhibitors");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationActivityTypes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationActivityTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationActivityTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationActivityTypes");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "ContinuingEducation",
                table: "FormationActivities");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "ContinuingEducation",
                table: "FormationActivities");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "ContinuingEducation",
                table: "FormationActivities");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "ContinuingEducation",
                table: "FormationActivities");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "GradePublicationDate",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropColumn(
                name: "ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularCourses");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances");

            migrationBuilder.DropColumn(
                name: "ExtracurricularAreaId",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Intranet",
                table: "ExtracurricularActivities");

            migrationBuilder.DropColumn(
                name: "LastGradePublishedDate",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropColumn(
                name: "ConceptToReplaceId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropColumn(
                name: "Condition",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropColumn(
                name: "StudentConditionId",
                schema: "Enrollment",
                table: "EnrollmentConcepts");

            migrationBuilder.DropColumn(
                name: "PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts");

            migrationBuilder.DropColumn(
                name: "GradePublicationDate",
                schema: "Intranet",
                table: "DeferredExamStudents");

            migrationBuilder.DropColumn(
                name: "CurricularDesignFile",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.DropColumn(
                name: "DependencyId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "InternshipCoordinatorId",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "DaysPerWeek",
                schema: "Cafeteria",
                table: "CafeteriaServiceTerms");

            migrationBuilder.DropColumn(
                name: "WeeksPerTerm",
                schema: "Cafeteria",
                table: "CafeteriaServiceTerms");

            migrationBuilder.DropColumn(
                name: "Seat",
                schema: "Admission",
                table: "AdmissionExamClassroomPostulants");

            migrationBuilder.DropColumn(
                name: "StudentCondition",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "AgreementTypeId",
                schema: "AcademicExchange",
                table: "AcademicAgreementTypes");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "AcademicExchange",
                table: "AcademicAgreements");

            migrationBuilder.EnsureSchema(
                name: "OpenId");

            migrationBuilder.RenameColumn(
                name: "ProjectConfigurationId",
                schema: "Evaluation",
                table: "Projects",
                newName: "FinalRubricId");

            migrationBuilder.RenameIndex(
                name: "IX_EvaluationProjects_ProjectConfigurationId",
                schema: "Evaluation",
                table: "Projects",
                newName: "IX_EvaluationProjects_FinalRubricId");

            migrationBuilder.RenameColumn(
                name: "ZoneType",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SuperiorEducationObtainedDegree2");

            migrationBuilder.RenameColumn(
                name: "Zone",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SuperiorEducationObtainedDegree1");

            migrationBuilder.RenameColumn(
                name: "WebCode",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SuperiorEducationInstitution2");

            migrationBuilder.RenameColumn(
                name: "SecondaryEducationSchoolId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SecondaryEducationProvinceId");

            migrationBuilder.RenameColumn(
                name: "SecondLanguage",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SuperiorEducationInstitution1");

            migrationBuilder.RenameColumn(
                name: "RoadType",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SuperiorEducationCareer2");

            migrationBuilder.RenameColumn(
                name: "Road",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SuperiorEducationCareer1");

            migrationBuilder.RenameColumn(
                name: "RepresentativeDocument",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "RepresentativeOcupation");

            migrationBuilder.RenameColumn(
                name: "RepresentativeCellphone",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "RepresentativeBusiness");

            migrationBuilder.RenameColumn(
                name: "RepresentativeAddress",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "Phone2");

            migrationBuilder.RenameColumn(
                name: "Preparation",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "Phone1");

            migrationBuilder.RenameColumn(
                name: "Postulation",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "Occupation");

            migrationBuilder.RenameColumn(
                name: "PostulantSituation",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "EmploymentStatus");

            migrationBuilder.RenameColumn(
                name: "Phone",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "Business");

            migrationBuilder.RenameColumn(
                name: "PaymentDate",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "SuperiorEducationEnds2");

            migrationBuilder.RenameIndex(
                name: "IX_PreuniversitaryPostulants_SecondaryEducationSchoolId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                newName: "IX_PreuniversitaryPostulants_SecondaryEducationProvinceId");

            migrationBuilder.RenameColumn(
                name: "EntityId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                newName: "CareerId");

            migrationBuilder.RenameColumn(
                name: "GroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupStudents",
                newName: "ExtracurricularCourseGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_ExtracurricularCourseGroupStudents_GroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupStudents",
                newName: "IX_ExtracurricularCourseGroupStudents_ExtracurricularCourseGroupId");

            migrationBuilder.RenameColumn(
                name: "GroupAssistanceId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                newName: "StudentId");

            migrationBuilder.RenameColumn(
                name: "GroupStudentId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                newName: "AssistanceId");

            migrationBuilder.RenameIndex(
                name: "IX_ExtracurricularCourseGroupAssistanceStudents_GroupAssistanceId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                newName: "IX_ExtracurricularCourseGroupAssistanceStudents_StudentId");

            migrationBuilder.RenameColumn(
                name: "EntityId",
                schema: "Intranet",
                table: "EvaluationReports",
                newName: "DeferredExamId");

            migrationBuilder.RenameIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_NormalizedUserName");

            migrationBuilder.RenameIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_NormalizedEmail");

            migrationBuilder.RenameIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                newName: "IX_AspNetRoles_NormalizedName");

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(900)",
                oldMaxLength: 900,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(900)",
                oldMaxLength: 900,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(900)",
                oldMaxLength: 900);

            migrationBuilder.AlterColumn<string>(
                name: "Specialty",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(900)",
                oldMaxLength: 900,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Year",
                schema: "Portal",
                table: "TransparencyResearchProjects",
                type: "int",
                nullable: false,
                defaultValue: 2022,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 2023);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "Intranet",
                table: "StudentPortfolios",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AlterColumn<string>(
                name: "TypeParentIllness",
                schema: "Intranet",
                table: "StudentInformations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(400)",
                oldMaxLength: 400,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                schema: "Enrollment",
                table: "Sections",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CareerId",
                schema: "Evaluation",
                table: "Projects",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AdvanceRubricId",
                schema: "Evaluation",
                table: "Projects",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "MaternalSurname",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Childrens",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DNI",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "HasOtherSuperiorEducation",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasTwoSuperiorEducations",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SecondaryEducationDepartmentId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SecondaryEducationDistrictId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SuperiorEducationEnds1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SuperiorEducationFinished1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SuperiorEducationFinished2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "SuperiorEducationStarts1",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "SuperiorEducationStarts2",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "WorkingCurrently",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "Intranet",
                table: "ExtracurricularCourseGroups",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ExtracurricularCourseGroupAssistanceId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "LastReportGeneratedDate",
                schema: "Intranet",
                table: "EvaluationReports",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "AcademicExchange",
                table: "AcademicAgreementTypes",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentPortfolios",
                schema: "Intranet",
                table: "StudentPortfolios",
                columns: new[] { "StudentId", "Type" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ExtracurricularCourseGroupAssistanceStudents",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "OpenIddictApplications",
                schema: "OpenId",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClientSecret = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConsentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Permissions = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostLogoutRedirectUris = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RedirectUris = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpenIddictApplications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OpenIddictScopes",
                schema: "OpenId",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ConcurrencyToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Resources = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpenIddictScopes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProjectRubrics",
                schema: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<byte>(type: "tinyint", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluationProjectRubrics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Applications",
                schema: "OpenId",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Application_OpenIddictApplications_Id",
                        column: x => x.Id,
                        principalSchema: "OpenId",
                        principalTable: "OpenIddictApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationUserAuthorized",
                schema: "OpenId",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Enabled = table.Column<bool>(type: "bit", nullable: false),
                    Scopes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationUserAuthorized", x => new { x.Id, x.UserId });
                    table.ForeignKey(
                        name: "FK_ApplicationUserAuthorized_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationUserAuthorized_OpenIddictApplications_Id",
                        column: x => x.Id,
                        principalSchema: "OpenId",
                        principalTable: "OpenIddictApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OpenIddictAuthorization",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ConcurrencyToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Scopes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpenIddictAuthorization", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpenIddictAuthorization_OpenIddictApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalSchema: "OpenId",
                        principalTable: "OpenIddictApplications",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProjectRubricItems",
                schema: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RubricId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Indicator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Max = table.Column<short>(type: "smallint", nullable: false),
                    Min = table.Column<short>(type: "smallint", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluationProjectRubricItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaluationProjectRubricItems_EvaluationProjectRubrics_RubricId",
                        column: x => x.RubricId,
                        principalSchema: "Evaluation",
                        principalTable: "ProjectRubrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OpenIddictTokens",
                schema: "OpenId",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ApplicationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AuthorizationId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ConcurrencyToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ExpirationDate = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Payload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Properties = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReferenceId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpenIddictTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpenIddictTokens_OpenIddictApplications_ApplicationId",
                        column: x => x.ApplicationId,
                        principalSchema: "OpenId",
                        principalTable: "OpenIddictApplications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OpenIddictTokens_OpenIddictAuthorization_AuthorizationId",
                        column: x => x.AuthorizationId,
                        principalTable: "OpenIddictAuthorization",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ProjectItemScores",
                schema: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectAdvanceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProjectRubricItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Score = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluationProjectItemScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaluationProjectItemScores_EvaluationProjectAdvances_ProjectAdvanceId",
                        column: x => x.ProjectAdvanceId,
                        principalSchema: "Evaluation",
                        principalTable: "ProjectAdvances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EvaluationProjectItemScores_EvaluationProjectRubricItems_ProjectRubricItemId",
                        column: x => x.ProjectRubricItemId,
                        principalSchema: "Evaluation",
                        principalTable: "ProjectRubricItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sections_ApplicationUserId",
                schema: "Enrollment",
                table: "Sections",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationProjects_AdvanceRubricId",
                schema: "Evaluation",
                table: "Projects",
                column: "AdvanceRubricId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryPostulants_SecondaryEducationDepartmentId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                column: "SecondaryEducationDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryPostulants_SecondaryEducationDistrictId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                column: "SecondaryEducationDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationCourses_CareerId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularCourseGroupAssistanceStudents_ExtracurricularCourseGroupAssistanceId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                column: "ExtracurricularCourseGroupAssistanceId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtracurricularCourseGroupAssistances_ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances",
                column: "ExtracurricularCourseGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationReports_DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports",
                column: "DeferredExamId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationUserAuthorized_UserId",
                schema: "OpenId",
                table: "ApplicationUserAuthorized",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_OpenIddictAuthorization_ApplicationId",
                table: "OpenIddictAuthorization",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_OpenIddictTokens_ApplicationId",
                schema: "OpenId",
                table: "OpenIddictTokens",
                column: "ApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_OpenIddictTokens_AuthorizationId",
                schema: "OpenId",
                table: "OpenIddictTokens",
                column: "AuthorizationId");

            migrationBuilder.CreateIndex(
                name: "IX_OpenIddictTokens_ReferenceId",
                schema: "OpenId",
                table: "OpenIddictTokens",
                column: "ReferenceId",
                unique: true,
                filter: "[ReferenceId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationProjectItemScores_ProjectAdvanceId",
                schema: "Evaluation",
                table: "ProjectItemScores",
                column: "ProjectAdvanceId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationProjectItemScores_ProjectRubricItemId",
                schema: "Evaluation",
                table: "ProjectItemScores",
                column: "ProjectRubricItemId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationProjectRubricItems_RubricId",
                schema: "Evaluation",
                table: "ProjectRubricItems",
                column: "RubricId");

            migrationBuilder.AddForeignKey(
                name: "FK_EvaluationReports_DeferredExams_DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports",
                column: "DeferredExamId",
                principalSchema: "Intranet",
                principalTable: "DeferredExams",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularCourseGroupAssistances_ExtracurricularCourseGroups_ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistances",
                column: "ExtracurricularCourseGroupId",
                principalSchema: "Intranet",
                principalTable: "ExtracurricularCourseGroups",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularCourseGroupAssistanceStudents_ExtracurricularCourseGroupAssistances_ExtracurricularCourseGroupAssistanceId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                column: "ExtracurricularCourseGroupAssistanceId",
                principalSchema: "Intranet",
                principalTable: "ExtracurricularCourseGroupAssistances",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularCourseGroupAssistanceStudents_Students_StudentId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupAssistanceStudents",
                column: "StudentId",
                principalSchema: "Generals",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtracurricularCourseGroupStudents_ExtracurricularCourseGroups_ExtracurricularCourseGroupId",
                schema: "Intranet",
                table: "ExtracurricularCourseGroupStudents",
                column: "ExtracurricularCourseGroupId",
                principalSchema: "Intranet",
                principalTable: "ExtracurricularCourseGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FormationCourses_Careers_CareerId",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PreuniversitaryPostulants_Departments_SecondaryEducationDepartmentId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                column: "SecondaryEducationDepartmentId",
                principalSchema: "Generals",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PreuniversitaryPostulants_Districts_SecondaryEducationDistrictId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                column: "SecondaryEducationDistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PreuniversitaryPostulants_Provinces_SecondaryEducationProvinceId",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                column: "SecondaryEducationProvinceId",
                principalSchema: "Generals",
                principalTable: "Provinces",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EvaluationProjects_Careers_CareerId",
                schema: "Evaluation",
                table: "Projects",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EvaluationProjects_EvaluationProjectRubrics_AdvanceRubricId",
                schema: "Evaluation",
                table: "Projects",
                column: "AdvanceRubricId",
                principalSchema: "Evaluation",
                principalTable: "ProjectRubrics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EvaluationProjects_EvaluationProjectRubrics_FinalRubricId",
                schema: "Evaluation",
                table: "Projects",
                column: "FinalRubricId",
                principalSchema: "Evaluation",
                principalTable: "ProjectRubrics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sections_AspNetUsers_ApplicationUserId",
                schema: "Enrollment",
                table: "Sections",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutoringMessages",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Cascade);
        }
    }
}
