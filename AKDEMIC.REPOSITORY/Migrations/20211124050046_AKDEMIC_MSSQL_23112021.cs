using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_23112021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "End",
                schema: "Laurassia",
                table: "VirtualClassStudents");

            migrationBuilder.DropColumn(
                name: "Start",
                schema: "Laurassia",
                table: "VirtualClassStudents");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "Laurassia",
                table: "VirtualClassRecordings");

            //migrationBuilder.DropColumn(
            //    name: "Url",
            //    schema: "Laurassia",
            //    table: "VirtualClassRecordings");

            migrationBuilder.RenameColumn(
                name: "Url",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                newName: "PlayUrl");

            //

            migrationBuilder.DropColumn(
                name: "Participants",
                schema: "Laurassia",
                table: "VirtualClassDetails");

            migrationBuilder.DropColumn(
                name: "StartUrl",
                schema: "Laurassia",
                table: "VirtualClass");

            //migrationBuilder.DropColumn(
            //    name: "ZoomId",
            //    schema: "Laurassia",
            //    table: "VirtualClass");

            migrationBuilder.RenameColumn(
                name: "ZoomId",
                schema: "Laurassia",
                table: "VirtualClass",
                newName: "Identifier");

            migrationBuilder.AlterColumn<string>(
                name: "Identifier",
                schema: "Laurassia",
                table: "VirtualClass",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "float");

            //

            migrationBuilder.DropColumn(
                name: "State",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "Calification",
                schema: "Laurassia",
                table: "VExams");

            //migrationBuilder.DropColumn(
            //    name: "Intent",
            //    schema: "Laurassia",
            //    table: "VExams");

            migrationBuilder.DropColumn(
                name: "IsPublished",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "ShowAll",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropColumn(
                name: "FileName",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "FileUrl",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "Date",
                schema: "Laurassia",
                table: "HomeworkStudentFiles");

            migrationBuilder.DropColumn(
                name: "FileName",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "FileUrl",
                schema: "Laurassia",
                table: "Homeworks");

            //migrationBuilder.DropColumn(
            //    name: "Intent",
            //    schema: "Laurassia",
            //    table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "Date",
                schema: "Laurassia",
                table: "HomeworkFiles");

            migrationBuilder.DropColumn(
                name: "MaxPoints",
                schema: "Laurassia",
                table: "ExamResolutions");

            migrationBuilder.DropColumn(
                name: "ClientId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "CurrentAccount",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "CurrentId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "User",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.EnsureSchema(
                name: "PreprofesionalPractice");

            migrationBuilder.AddColumn<bool>(
                name: "PercentageRaitingScale",
                schema: "TeachingManagement",
                table: "PerformanceEvaluations",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RubricType",
                schema: "Laurassia",
                table: "VQuestions",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "DownloadUrl",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "End",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            //migrationBuilder.AddColumn<string>(
            //    name: "PlayUrl",
            //    schema: "Laurassia",
            //    table: "VirtualClassRecordings",
            //    nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Start",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "VirtualClass",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "VirtualClass",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "Identifier",
            //    schema: "Laurassia",
            //    table: "VirtualClass",
            //    nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Integration",
                schema: "Laurassia",
                table: "VirtualClass",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<Guid>(
                name: "VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClass",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "VForums",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "VExams",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            //migrationBuilder.AddColumn<int>(
            //    name: "Attempts",
            //    schema: "Laurassia",
            //    table: "VExams",
            //    nullable: false,
            //    defaultValue: 0);

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "Readings",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            //migrationBuilder.AddColumn<byte>(
            //    name: "Attempts",
            //    schema: "Laurassia",
            //    table: "Homeworks",
            //    nullable: false,
            //    defaultValue: (byte)0);

            migrationBuilder.RenameColumn(
                name: "Intent",
                schema: "Laurassia",
                table: "Homeworks",
                newName: "Attempts");

            migrationBuilder.RenameColumn(
                name: "Intent",
                schema: "Laurassia",
                table: "VExams",
                newName: "Attempts");
            //

            migrationBuilder.AddColumn<bool>(
                name: "IsLikert",
                schema: "Intranet",
                table: "SurveyItems",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "EventCertificationId",
                schema: "Intranet",
                table: "Events",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasCertification",
                schema: "Intranet",
                table: "Events",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "EventRoles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "EventRoles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "EventRoles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "EventRoles",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEnabled",
                schema: "EconomicManagement",
                table: "Concepts",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ConceptId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "CurrentAccountId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentAccountName",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalUserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsValid",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "UserFullName",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EntityCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "EntityCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CurrentAccountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CurrentAccountLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ConceptBankCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ConceptBankCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CashierCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CashierCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BankConditionStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BankConditionLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "AgentCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "AgentCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<byte>(
                name: "DocumentType",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateTable(
                name: "DocumentTemplates",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Html = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentToValidates",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    ConceptId = table.Column<Guid>(nullable: true),
                    CurrentAccountId = table.Column<Guid>(nullable: true),
                    Code = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Amount = table.Column<decimal>(nullable: false),
                    Date = table.Column<DateTime>(nullable: false),
                    SecuenceCode = table.Column<string>(nullable: true),
                    BankCashierCode = table.Column<string>(nullable: true),
                    BankAgentCode = table.Column<string>(nullable: true),
                    BankCondition = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentToValidates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentToValidates_Concepts_ConceptId",
                        column: x => x.ConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaymentToValidates_CurrentAccounts_CurrentAccountId",
                        column: x => x.CurrentAccountId,
                        principalSchema: "EconomicManagement",
                        principalTable: "CurrentAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaymentToValidates_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CourseSyllabusObservations",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    CourseSyllabusId = table.Column<Guid>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Completed = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSyllabusObservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseSyllabusObservations_CourseSyllabus_CourseSyllabusId",
                        column: x => x.CourseSyllabusId,
                        principalSchema: "Enrollment",
                        principalTable: "CourseSyllabus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseSyllabusObservations_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EventCareers",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    EventId = table.Column<Guid>(nullable: false),
                    CareerId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventCareers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventCareers_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EventCareers_Events_EventId",
                        column: x => x.EventId,
                        principalSchema: "Intranet",
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EventCertifications",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Title = table.Column<string>(maxLength: 350, nullable: true),
                    Content = table.Column<string>(maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventCertifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EventEvidences",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    IsPicture = table.Column<bool>(nullable: false),
                    FilePath = table.Column<string>(nullable: true),
                    EventId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventEvidences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventEvidences_Events_EventId",
                        column: x => x.EventId,
                        principalSchema: "Intranet",
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AgreementFormats",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Title = table.Column<string>(maxLength: 300, nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    State = table.Column<int>(nullable: false),
                    ApprovedAt = table.Column<DateTime>(nullable: true),
                    Observations = table.Column<string>(maxLength: 800, nullable: true),
                    ApprovedUserId = table.Column<string>(nullable: true),
                    CompanyId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgreementFormats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgreementFormats_AspNetUsers_ApprovedUserId",
                        column: x => x.ApprovedUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgreementFormats_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "JobExchange",
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AgreementTemplates",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Title = table.Column<string>(maxLength: 300, nullable: true),
                    FilePath = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgreementTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DidacticalMaterials",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Title = table.Column<string>(maxLength: 350, nullable: true),
                    Description = table.Column<string>(maxLength: 4000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DidacticalMaterials", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HomeworkStudentFeedbackFiles",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    HomeworkStudentId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeworkStudentFeedbackFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HomeworkStudentFeedbackFiles_HomeworkStudent_HomeworkStudentId",
                        column: x => x.HomeworkStudentId,
                        principalSchema: "Laurassia",
                        principalTable: "HomeworkStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuestionRubrics",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    VQuestionId = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    Score = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionRubrics", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionRubrics_VQuestions_VQuestionId",
                        column: x => x.VQuestionId,
                        principalSchema: "Laurassia",
                        principalTable: "VQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VirtualClassLogs",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    VirtualClassId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Start = table.Column<DateTime>(nullable: false),
                    End = table.Column<DateTime>(nullable: false),
                    Duration = table.Column<TimeSpan>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VirtualClassLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VirtualClassLogs_VirtualClass_VirtualClassId",
                        column: x => x.VirtualClassId,
                        principalSchema: "Laurassia",
                        principalTable: "VirtualClass",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InternshipValidationRequests",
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
                name: "DidacticalMaterialFiles",
                schema: "JobExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(maxLength: 200, nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    DidacticalMaterialId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DidacticalMaterialFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DidacticalMaterialFiles_DidacticalMaterials_DidacticalMaterialId",
                        column: x => x.DidacticalMaterialId,
                        principalSchema: "JobExchange",
                        principalTable: "DidacticalMaterials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuestionRubricDetails",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    QuestionRubricId = table.Column<Guid>(nullable: false),
                    Score = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionRubricDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionRubricDetails_QuestionRubrics_QuestionRubricId",
                        column: x => x.QuestionRubricId,
                        principalSchema: "Laurassia",
                        principalTable: "QuestionRubrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuestionRubricStudents",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Score = table.Column<decimal>(nullable: false),
                    Feedback = table.Column<string>(nullable: true),
                    VExamDetailId = table.Column<Guid>(nullable: false),
                    QuestionRubricDetailId = table.Column<Guid>(nullable: true),
                    QuestionRubricId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionRubricStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QuestionRubricStudents_QuestionRubricDetails_QuestionRubricDetailId",
                        column: x => x.QuestionRubricDetailId,
                        principalSchema: "Laurassia",
                        principalTable: "QuestionRubricDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuestionRubricStudents_QuestionRubrics_QuestionRubricId",
                        column: x => x.QuestionRubricId,
                        principalSchema: "Laurassia",
                        principalTable: "QuestionRubrics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuestionRubricStudents_VExamDetails_VExamDetailId",
                        column: x => x.VExamDetailId,
                        principalSchema: "Laurassia",
                        principalTable: "VExamDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VirtualClass_VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClass",
                column: "VirtualClassDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Events_EventCertificationId",
                schema: "Intranet",
                table: "Events",
                column: "EventCertificationId");

            migrationBuilder.CreateIndex(
                name: "IX_BankTemporalPayments_ConceptId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "ConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_BankTemporalPayments_CurrentAccountId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "CurrentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_BankTemporalPayments_ExternalUserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "ExternalUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BankTemporalPayments_UserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentToValidates_ConceptId",
                schema: "EconomicManagement",
                table: "PaymentToValidates",
                column: "ConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentToValidates_CurrentAccountId",
                schema: "EconomicManagement",
                table: "PaymentToValidates",
                column: "CurrentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentToValidates_UserId",
                schema: "EconomicManagement",
                table: "PaymentToValidates",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSyllabusObservations_CourseSyllabusId",
                schema: "Enrollment",
                table: "CourseSyllabusObservations",
                column: "CourseSyllabusId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSyllabusObservations_UserId",
                schema: "Enrollment",
                table: "CourseSyllabusObservations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_EventCareers_CareerId",
                schema: "Intranet",
                table: "EventCareers",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_EventCareers_EventId",
                schema: "Intranet",
                table: "EventCareers",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_EventEvidences_EventId",
                schema: "Intranet",
                table: "EventEvidences",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_AgreementFormats_ApprovedUserId",
                schema: "JobExchange",
                table: "AgreementFormats",
                column: "ApprovedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_AgreementFormats_CompanyId",
                schema: "JobExchange",
                table: "AgreementFormats",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DidacticalMaterialFiles_DidacticalMaterialId",
                schema: "JobExchange",
                table: "DidacticalMaterialFiles",
                column: "DidacticalMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeworkStudentFeedbackFiles_HomeworkStudentId",
                schema: "Laurassia",
                table: "HomeworkStudentFeedbackFiles",
                column: "HomeworkStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionRubricDetails_QuestionRubricId",
                schema: "Laurassia",
                table: "QuestionRubricDetails",
                column: "QuestionRubricId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionRubrics_VQuestionId",
                schema: "Laurassia",
                table: "QuestionRubrics",
                column: "VQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionRubricStudents_QuestionRubricDetailId",
                schema: "Laurassia",
                table: "QuestionRubricStudents",
                column: "QuestionRubricDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionRubricStudents_QuestionRubricId",
                schema: "Laurassia",
                table: "QuestionRubricStudents",
                column: "QuestionRubricId");

            migrationBuilder.CreateIndex(
                name: "IX_QuestionRubricStudents_VExamDetailId",
                schema: "Laurassia",
                table: "QuestionRubricStudents",
                column: "VExamDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_VirtualClassLogs_VirtualClassId",
                schema: "Laurassia",
                table: "VirtualClassLogs",
                column: "VirtualClassId");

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
                name: "FK_BankTemporalPayments_Concepts_ConceptId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "ConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BankTemporalPayments_CurrentAccounts_CurrentAccountId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "CurrentAccountId",
                principalSchema: "EconomicManagement",
                principalTable: "CurrentAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BankTemporalPayments_ExternalUsers_ExternalUserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "ExternalUserId",
                principalSchema: "Generals",
                principalTable: "ExternalUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BankTemporalPayments_AspNetUsers_UserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Events_EventCertifications_EventCertificationId",
                schema: "Intranet",
                table: "Events",
                column: "EventCertificationId",
                principalSchema: "Intranet",
                principalTable: "EventCertifications",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VirtualClass_VirtualClassDetails_VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClass",
                column: "VirtualClassDetailId",
                principalSchema: "Laurassia",
                principalTable: "VirtualClassDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BankTemporalPayments_Concepts_ConceptId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_BankTemporalPayments_CurrentAccounts_CurrentAccountId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_BankTemporalPayments_ExternalUsers_ExternalUserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_BankTemporalPayments_AspNetUsers_UserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropForeignKey(
                name: "FK_Events_EventCertifications_EventCertificationId",
                schema: "Intranet",
                table: "Events");

            migrationBuilder.DropForeignKey(
                name: "FK_VirtualClass_VirtualClassDetails_VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClass");

            migrationBuilder.DropTable(
                name: "DocumentTemplates",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropTable(
                name: "PaymentToValidates",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "CourseSyllabusObservations",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "EventCareers",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "EventCertifications",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "EventEvidences",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "AgreementFormats",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "AgreementTemplates",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "DidacticalMaterialFiles",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "HomeworkStudentFeedbackFiles",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "QuestionRubricStudents",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "VirtualClassLogs",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "InternshipValidationRequests",
                schema: "PreprofesionalPractice");

            migrationBuilder.DropTable(
                name: "DidacticalMaterials",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "QuestionRubricDetails",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "QuestionRubrics",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_VirtualClass_VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClass");

            migrationBuilder.DropIndex(
                name: "IX_Events_EventCertificationId",
                schema: "Intranet",
                table: "Events");

            migrationBuilder.DropIndex(
                name: "IX_BankTemporalPayments_ConceptId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropIndex(
                name: "IX_BankTemporalPayments_CurrentAccountId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropIndex(
                name: "IX_BankTemporalPayments_ExternalUserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropIndex(
                name: "IX_BankTemporalPayments_UserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "PercentageRaitingScale",
                schema: "TeachingManagement",
                table: "PerformanceEvaluations");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationCriterions");

            migrationBuilder.DropColumn(
                name: "RubricType",
                schema: "Laurassia",
                table: "VQuestions");

            migrationBuilder.DropColumn(
                name: "DownloadUrl",
                schema: "Laurassia",
                table: "VirtualClassRecordings");

            migrationBuilder.DropColumn(
                name: "End",
                schema: "Laurassia",
                table: "VirtualClassRecordings");

            //migrationBuilder.DropColumn(
            //    name: "PlayUrl",
            //    schema: "Laurassia",
            //    table: "VirtualClassRecordings");

            migrationBuilder.RenameColumn(
                name: "PlayUrl",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                newName: "Url");

            migrationBuilder.DropColumn(
                name: "Start",
                schema: "Laurassia",
                table: "VirtualClassRecordings");

            //migrationBuilder.DropColumn(
            //    name: "Identifier",
            //    schema: "Laurassia",
            //    table: "VirtualClass");

            migrationBuilder.AlterColumn<double>(
                name: "Identifier",
                schema: "Laurassia",
                table: "VirtualClass",
                type: "float",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.RenameColumn(
                name: "Identifier",
                schema: "Laurassia",
                table: "VirtualClass",
                newName: "ZoomId");

            //

            migrationBuilder.DropColumn(
                name: "Integration",
                schema: "Laurassia",
                table: "VirtualClass");

            migrationBuilder.DropColumn(
                name: "VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClass");

            migrationBuilder.RenameColumn(
                name: "Attempts",
                schema: "Laurassia",
                table: "Homeworks",
                newName: "Intent");

            migrationBuilder.RenameColumn(
                name: "Attempts",
                schema: "Laurassia",
                table: "VExams",
                newName: "Intent");

            //migrationBuilder.DropColumn(
            //    name: "Attempts",
            //    schema: "Laurassia",
            //    table: "VExams");

            //migrationBuilder.DropColumn(
            //    name: "Attempts",
            //    schema: "Laurassia",
            //    table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "IsLikert",
                schema: "Intranet",
                table: "SurveyItems");

            migrationBuilder.DropColumn(
                name: "EventCertificationId",
                schema: "Intranet",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "HasCertification",
                schema: "Intranet",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "EventRoles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "EventRoles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "EventRoles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "EventRoles");

            migrationBuilder.DropColumn(
                name: "IsEnabled",
                schema: "EconomicManagement",
                table: "Concepts");

            migrationBuilder.DropColumn(
                name: "CurrentAccountId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "CurrentAccountName",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "ExternalUserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "IsValid",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "UserFullName",
                schema: "EconomicManagement",
                table: "BankTemporalPayments");

            migrationBuilder.DropColumn(
                name: "DocumentType",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.AddColumn<DateTime>(
                name: "End",
                schema: "Laurassia",
                table: "VirtualClassStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Start",
                schema: "Laurassia",
                table: "VirtualClassStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                type: "nvarchar(max)",
                nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "Url",
            //    schema: "Laurassia",
            //    table: "VirtualClassRecordings",
            //    type: "nvarchar(max)",
            //    nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Participants",
                schema: "Laurassia",
                table: "VirtualClassDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "VirtualClass",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "VirtualClass",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<string>(
                name: "StartUrl",
                schema: "Laurassia",
                table: "VirtualClass",
                type: "nvarchar(max)",
                nullable: true);

            //migrationBuilder.AddColumn<double>(
            //    name: "ZoomId",
            //    schema: "Laurassia",
            //    table: "VirtualClass",
            //    type: "float",
            //    nullable: false,
            //    defaultValue: 0.0);

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "VForums",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "VForums",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                schema: "Laurassia",
                table: "VForums",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "VExams",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Calification",
                schema: "Laurassia",
                table: "VExams",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            //migrationBuilder.AddColumn<int>(
            //    name: "Intent",
            //    schema: "Laurassia",
            //    table: "VExams",
            //    type: "int",
            //    nullable: false,
            //    defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublished",
                schema: "Laurassia",
                table: "VExams",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ShowAll",
                schema: "Laurassia",
                table: "VExams",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "VExams",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "Readings",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "Readings",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                schema: "Laurassia",
                table: "Readings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                schema: "Laurassia",
                table: "HomeworkStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileUrl",
                schema: "Laurassia",
                table: "HomeworkStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                schema: "Laurassia",
                table: "HomeworkStudentFiles",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "Laurassia",
                table: "Homeworks",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                schema: "Laurassia",
                table: "Homeworks",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileUrl",
                schema: "Laurassia",
                table: "Homeworks",
                type: "nvarchar(max)",
                nullable: true);

            //migrationBuilder.AddColumn<byte>(
            //    name: "Intent",
            //    schema: "Laurassia",
            //    table: "Homeworks",
            //    type: "tinyint",
            //    nullable: false,
            //    defaultValue: (byte)0);

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                schema: "Laurassia",
                table: "HomeworkFiles",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<decimal>(
                name: "MaxPoints",
                schema: "Laurassia",
                table: "ExamResolutions",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ConceptId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClientId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CurrentAccount",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CurrentId",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "User",
                schema: "EconomicManagement",
                table: "BankTemporalPayments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EntityCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EntityCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CurrentAccountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CurrentAccountLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ConceptBankCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ConceptBankCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CashierCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CashierCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BankConditionStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BankConditionLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AgentCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AgentCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldNullable: true);
        }
    }
}
