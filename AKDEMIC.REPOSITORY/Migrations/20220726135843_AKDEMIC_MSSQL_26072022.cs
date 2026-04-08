using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_26072022 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_UserExternalProcedures_UserExternalProcedureId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProcedureDerivations_ActivityProcedures_ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropForeignKey(
                name: "FK_ClinicHistories_Students_StudentId",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_DeferredExams_StudentSections_StudentSectionId",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAppointments_Students_StudentId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropForeignKey(
                name: "FK_NutritionalRecords_Students_StudentId",
                schema: "Intranet",
                table: "NutritionalRecords");

            migrationBuilder.DropIndex(
                name: "IX_NutritionalRecords_StudentId",
                schema: "Intranet",
                table: "NutritionalRecords");

            migrationBuilder.DropIndex(
                name: "IX_MedicalAppointments_StudentId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropIndex(
                name: "IX_DeferredExams_StudentSectionId",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropIndex(
                name: "IX_ClinicHistories_StudentId",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropIndex(
                name: "IX_UserProcedureDerivations_ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_UserExternalProcedureId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "StudentId",
                schema: "Intranet",
                table: "NutritionalRecords");

            migrationBuilder.DropColumn(
                name: "StudentId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "Commentary",
                schema: "Intranet",
                table: "ExternalPersons");

            migrationBuilder.DropColumn(
                name: "Grade",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "StudentSectionId",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "StudentId",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropColumn(
                name: "ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropColumn(
                name: "Date",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "Details",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "HiredService",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "UserExternalProcedureId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "TeachingManagement",
                table: "NonTeachingLoadDeliverables",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherAcademicActivities",
                schema: "TeachingManagement",
                table: "ExtraTeachingLoads",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClassroomId",
                schema: "Intranet",
                table: "DeferredExams",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "DeferredExams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "DeferredExams",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndTime",
                schema: "Intranet",
                table: "DeferredExams",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SectionId",
                schema: "Intranet",
                table: "DeferredExams",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartTime",
                schema: "Intranet",
                table: "DeferredExams",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "DeferredExams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "DeferredExams",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ClinicHistories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ClinicHistories",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ClinicHistories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ClinicHistories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Intranet",
                table: "ClinicHistories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Commentary",
                schema: "Intranet",
                table: "CampaignPersons",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "CampaignPersons",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "CampaignPersons",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "CampaignPersons",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "CampaignPersons",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "InstitutionalWelfare",
                table: "MedicalDiagnostics",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "AcademicProgramId",
                schema: "Evaluation",
                table: "Projects",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<DateTime>(
                name: "SyllabusDownloadDate",
                schema: "Enrollment",
                table: "StudentSections",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Enabled",
                schema: "Enrollment",
                table: "EvaluationTypes",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "FinalFileUrl",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FinalFileUrl",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProcedureTaskId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "FinalUrl",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CourseId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "MaximumRequestByTerm",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolutiveActsValidatorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CampusId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ComplaintTypeId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DateTimeResponse",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Detail",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalUserId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<byte>(
                name: "HiredType",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: false,
                defaultValue: (byte)2);

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "UnitName",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserResponse",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReniecPicture",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerifiedBy",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedDate",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Admission",
                table: "AdmissionTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "AdmissionExamChannels",
                schema: "Admission",
                columns: table => new
                {
                    AdmissionExamId = table.Column<Guid>(nullable: false),
                    ChannelId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionExamChannels", x => new { x.AdmissionExamId, x.ChannelId });
                    table.ForeignKey(
                        name: "FK_AdmissionExamChannels_AdmissionExams_AdmissionExamId",
                        column: x => x.AdmissionExamId,
                        principalSchema: "Admission",
                        principalTable: "AdmissionExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AdmissionExamChannels_Channels_ChannelId",
                        column: x => x.ChannelId,
                        principalSchema: "Enrollment",
                        principalTable: "Channels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DegreeProjectDirectors",
                schema: "Degree",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Surnames = table.Column<string>(nullable: true),
                    IdentificationCard = table.Column<string>(nullable: true),
                    PhoneNumber = table.Column<string>(nullable: true),
                    Sex = table.Column<byte>(nullable: false),
                    CountryId = table.Column<Guid>(nullable: false),
                    DepartmentId = table.Column<Guid>(nullable: false),
                    CivilStatus = table.Column<byte>(nullable: false),
                    Address = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DegreeProjectDirectors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DegreeProjectDirectors_Countries_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "Generals",
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DegreeProjectDirectors_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalSchema: "Generals",
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComplaintTypes",
                schema: "DocumentaryProcedure",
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
                    table.PrimaryKey("PK_ComplaintTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProcedureAdmissionTypes",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ProcedureId = table.Column<Guid>(nullable: false),
                    AdmissionTypeId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcedureAdmissionTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProcedureAdmissionTypes_AdmissionTypes_AdmissionTypeId",
                        column: x => x.AdmissionTypeId,
                        principalSchema: "Admission",
                        principalTable: "AdmissionTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProcedureAdmissionTypes_Procedures_ProcedureId",
                        column: x => x.ProcedureId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "Procedures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConceptGroups",
                schema: "EconomicManagement",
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
                    table.PrimaryKey("PK_ConceptGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeferredExamStudents",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    DeferredExamId = table.Column<Guid>(nullable: false),
                    StudentId = table.Column<Guid>(nullable: false),
                    Status = table.Column<byte>(nullable: false),
                    Grade = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeferredExamStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeferredExamStudents_DeferredExams_DeferredExamId",
                        column: x => x.DeferredExamId,
                        principalSchema: "Intranet",
                        principalTable: "DeferredExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeferredExamStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConceptGroupDetails",
                schema: "EconomicManagement",
                columns: table => new
                {
                    ConceptId = table.Column<Guid>(nullable: false),
                    ConceptGroupId = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptGroupDetails", x => new { x.ConceptGroupId, x.ConceptId });
                    table.ForeignKey(
                        name: "FK_ConceptGroupDetails_ConceptGroups_ConceptGroupId",
                        column: x => x.ConceptGroupId,
                        principalSchema: "EconomicManagement",
                        principalTable: "ConceptGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConceptGroupDetails_Concepts_ConceptId",
                        column: x => x.ConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalAppointments_UserId",
                schema: "Intranet",
                table: "MedicalAppointments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationReports_DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports",
                column: "DeferredExamId");

            migrationBuilder.CreateIndex(
                name: "IX_DeferredExams_ClassroomId",
                schema: "Intranet",
                table: "DeferredExams",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_DeferredExams_SectionId",
                schema: "Intranet",
                table: "DeferredExams",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicHistories_UserId",
                schema: "Intranet",
                table: "ClinicHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProcedureDerivations_ProcedureTaskId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                column: "ProcedureTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Dependencies_ResolutiveActsValidatorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "ResolutiveActsValidatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_CampusId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "CampusId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_ComplaintTypeId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "ComplaintTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_ExternalUserId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "ExternalUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_UserId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionExamChannels_ChannelId",
                schema: "Admission",
                table: "AdmissionExamChannels",
                column: "ChannelId");

            migrationBuilder.CreateIndex(
                name: "IX_DegreeProjectDirectors_CountryId",
                schema: "Degree",
                table: "DegreeProjectDirectors",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_DegreeProjectDirectors_DepartmentId",
                schema: "Degree",
                table: "DegreeProjectDirectors",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcedureAdmissionTypes_AdmissionTypeId",
                schema: "DocumentaryProcedure",
                table: "ProcedureAdmissionTypes",
                column: "AdmissionTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcedureAdmissionTypes_ProcedureId",
                schema: "DocumentaryProcedure",
                table: "ProcedureAdmissionTypes",
                column: "ProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_ConceptGroupDetails_ConceptId",
                schema: "EconomicManagement",
                table: "ConceptGroupDetails",
                column: "ConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_DeferredExamStudents_DeferredExamId",
                schema: "Intranet",
                table: "DeferredExamStudents",
                column: "DeferredExamId");

            migrationBuilder.CreateIndex(
                name: "IX_DeferredExamStudents_StudentId",
                schema: "Intranet",
                table: "DeferredExamStudents",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_Campuses_CampusId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "CampusId",
                principalSchema: "Enrollment",
                principalTable: "Campuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_ComplaintTypes_ComplaintTypeId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "ComplaintTypeId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "ComplaintTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_ExternalUsers_ExternalUserId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "ExternalUserId",
                principalSchema: "Generals",
                principalTable: "ExternalUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_AspNetUsers_UserId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Dependencies_AspNetUsers_ResolutiveActsValidatorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                column: "ResolutiveActsValidatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProcedureDerivations_ProcedureTasks_ProcedureTaskId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                column: "ProcedureTaskId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "ProcedureTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClinicHistories_AspNetUsers_UserId",
                schema: "Intranet",
                table: "ClinicHistories",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DeferredExams_Classrooms_ClassroomId",
                schema: "Intranet",
                table: "DeferredExams",
                column: "ClassroomId",
                principalSchema: "Enrollment",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DeferredExams_Sections_SectionId",
                schema: "Intranet",
                table: "DeferredExams",
                column: "SectionId",
                principalSchema: "Enrollment",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EvaluationReports_DeferredExams_DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports",
                column: "DeferredExamId",
                principalSchema: "Intranet",
                principalTable: "DeferredExams",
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
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_Campuses_CampusId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_ComplaintTypes_ComplaintTypeId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_ExternalUsers_ExternalUserId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Complaints_AspNetUsers_UserId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropForeignKey(
                name: "FK_Dependencies_AspNetUsers_ResolutiveActsValidatorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropForeignKey(
                name: "FK_UserProcedureDerivations_ProcedureTasks_ProcedureTaskId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropForeignKey(
                name: "FK_ClinicHistories_AspNetUsers_UserId",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_DeferredExams_Classrooms_ClassroomId",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropForeignKey(
                name: "FK_DeferredExams_Sections_SectionId",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropForeignKey(
                name: "FK_EvaluationReports_DeferredExams_DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAppointments_AspNetUsers_UserId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropTable(
                name: "AdmissionExamChannels",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "DegreeProjectDirectors",
                schema: "Degree");

            migrationBuilder.DropTable(
                name: "ComplaintTypes",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropTable(
                name: "ProcedureAdmissionTypes",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropTable(
                name: "ConceptGroupDetails",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "DeferredExamStudents",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "ConceptGroups",
                schema: "EconomicManagement");

            migrationBuilder.DropIndex(
                name: "IX_MedicalAppointments_UserId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropIndex(
                name: "IX_EvaluationReports_DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropIndex(
                name: "IX_DeferredExams_ClassroomId",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropIndex(
                name: "IX_DeferredExams_SectionId",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropIndex(
                name: "IX_ClinicHistories_UserId",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropIndex(
                name: "IX_UserProcedureDerivations_ProcedureTaskId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropIndex(
                name: "IX_Dependencies_ResolutiveActsValidatorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_CampusId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_ComplaintTypeId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_ExternalUserId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropIndex(
                name: "IX_Complaints_UserId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationQuestions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "TeachingManagement",
                table: "NonTeachingLoadDeliverables");

            migrationBuilder.DropColumn(
                name: "OtherAcademicActivities",
                schema: "TeachingManagement",
                table: "ExtraTeachingLoads");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "DeferredExamId",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropColumn(
                name: "ClassroomId",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "EndTime",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "SectionId",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "StartTime",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "DeferredExams");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Intranet",
                table: "ClinicHistories");

            migrationBuilder.DropColumn(
                name: "Commentary",
                schema: "Intranet",
                table: "CampaignPersons");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "CampaignPersons");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "CampaignPersons");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "CampaignPersons");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "CampaignPersons");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "InstitutionalWelfare",
                table: "MedicalDiagnostics");

            migrationBuilder.DropColumn(
                name: "SyllabusDownloadDate",
                schema: "Enrollment",
                table: "StudentSections");

            migrationBuilder.DropColumn(
                name: "Enabled",
                schema: "Enrollment",
                table: "EvaluationTypes");

            migrationBuilder.DropColumn(
                name: "FinalFileUrl",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropColumn(
                name: "FinalFileUrl",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropColumn(
                name: "ProcedureTaskId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropColumn(
                name: "FinalUrl",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures");

            migrationBuilder.DropColumn(
                name: "CourseId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures");

            migrationBuilder.DropColumn(
                name: "MaximumRequestByTerm",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "ResolutiveActsValidatorId",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "CampusId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "ComplaintTypeId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "DateTimeResponse",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "Detail",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "ExternalUserId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "HiredType",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "UnitName",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "UserResponse",
                schema: "DocumentaryProcedure",
                table: "Complaints");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "ReniecPicture",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "VerifiedBy",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "VerifiedDate",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.AddColumn<Guid>(
                name: "StudentId",
                schema: "Intranet",
                table: "NutritionalRecords",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentId",
                schema: "Intranet",
                table: "MedicalAppointments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Commentary",
                schema: "Intranet",
                table: "ExternalPersons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Grade",
                schema: "Intranet",
                table: "DeferredExams",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentSectionId",
                schema: "Intranet",
                table: "DeferredExams",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "Intranet",
                table: "DeferredExams",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<Guid>(
                name: "StudentId",
                schema: "Intranet",
                table: "ClinicHistories",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "AcademicProgramId",
                schema: "Evaluation",
                table: "Projects",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Details",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "HiredService",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<Guid>(
                name: "UserExternalProcedureId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_NutritionalRecords_StudentId",
                schema: "Intranet",
                table: "NutritionalRecords",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalAppointments_StudentId",
                schema: "Intranet",
                table: "MedicalAppointments",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_DeferredExams_StudentSectionId",
                schema: "Intranet",
                table: "DeferredExams",
                column: "StudentSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicHistories_StudentId",
                schema: "Intranet",
                table: "ClinicHistories",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProcedureDerivations_ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                column: "ActivityProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_Complaints_UserExternalProcedureId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "UserExternalProcedureId");

            migrationBuilder.AddForeignKey(
                name: "FK_Complaints_UserExternalProcedures_UserExternalProcedureId",
                schema: "DocumentaryProcedure",
                table: "Complaints",
                column: "UserExternalProcedureId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "UserExternalProcedures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserProcedureDerivations_ActivityProcedures_ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                column: "ActivityProcedureId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "ActivityProcedures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClinicHistories_Students_StudentId",
                schema: "Intranet",
                table: "ClinicHistories",
                column: "StudentId",
                principalSchema: "Generals",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DeferredExams_StudentSections_StudentSectionId",
                schema: "Intranet",
                table: "DeferredExams",
                column: "StudentSectionId",
                principalSchema: "Enrollment",
                principalTable: "StudentSections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAppointments_Students_StudentId",
                schema: "Intranet",
                table: "MedicalAppointments",
                column: "StudentId",
                principalSchema: "Generals",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NutritionalRecords_Students_StudentId",
                schema: "Intranet",
                table: "NutritionalRecords",
                column: "StudentId",
                principalSchema: "Generals",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
