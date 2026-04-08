using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_14072023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_Campuses_CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_Careers_CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_Concepts_ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_StudentScales_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_Terms_TermId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropTable(
                name: "StudentEnrollmentFees",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "WorkerChildrenInformations",
                schema: "Scale");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentFees_CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentFees_CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentFees_ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "FatherIsAlive",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "FatherMaternalName",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "FatherName",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "FatherPaternalName",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "MotherIsAlive",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "MotherMaternalName",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "MotherName",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "MotherPaternalName",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropColumn(
                name: "CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "DebtPercentage",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails");

            migrationBuilder.RenameColumn(
                name: "TermId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                newName: "EnrollmentFeeTermId");

            migrationBuilder.RenameIndex(
                name: "IX_EnrollmentFees_TermId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                newName: "IX_EnrollmentFees_EnrollmentFeeTermId");

            migrationBuilder.AddColumn<Guid>(
                name: "PayrollTypeId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ServerTypeId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SituationId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaxStudyLevel",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AdministrativeTableId",
                schema: "Payroll",
                table: "WageItems",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "PayrollConceptId",
                schema: "Payroll",
                table: "WageItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EnrollmentFeeId",
                schema: "Generals",
                table: "Students",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Commission",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Contribution",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "InsurableAmount",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Insurance",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Scale",
                table: "Institutions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Scale",
                table: "Institutions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Scale",
                table: "Institutions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Scale",
                table: "Institutions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EvaluationReportDate",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Grade",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Resolution",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UrlFile",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "Count",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Total",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "FeeNumber",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "ContasoftConceptId",
                schema: "EconomicManagement",
                table: "Concepts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmployerMaintenances",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Pdt = table.Column<bool>(type: "bit", nullable: false),
                    ConceptTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployerMaintenances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployerMaintenances_AdministrativeTables_ConceptTypeId",
                        column: x => x.ConceptTypeId,
                        principalSchema: "Payroll",
                        principalTable: "AdministrativeTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EnrollmentFeeTemplates",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnrollmentFeeTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EnrollmentFeeTerms",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentScaleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CampusId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CareerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnrollmentFeeTerms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnrollmentFeeTerms_Campuses_CampusId",
                        column: x => x.CampusId,
                        principalSchema: "Enrollment",
                        principalTable: "Campuses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnrollmentFeeTerms_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnrollmentFeeTerms_Concepts_ConceptId",
                        column: x => x.ConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnrollmentFeeTerms_StudentScales_StudentScaleId",
                        column: x => x.StudentScaleId,
                        principalSchema: "Generals",
                        principalTable: "StudentScales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EnrollmentFeeTerms_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PayrollConcepts",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    NormDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NormDetail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PayrollConcepts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RemunerationMaintenances",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RemunerationCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RemunerationDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Import = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Pdt = table.Column<bool>(type: "bit", nullable: false),
                    ServerTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ConceptTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ConceptCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RemunerationMaintenances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RemunerationMaintenances_AdministrativeTables_ConceptTypeId",
                        column: x => x.ConceptTypeId,
                        principalSchema: "Payroll",
                        principalTable: "AdministrativeTables",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RemunerationMaintenances_AdministrativeTables_ServerTypeId",
                        column: x => x.ServerTypeId,
                        principalSchema: "Payroll",
                        principalTable: "AdministrativeTables",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RemunerationPayrollTypes",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WageItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PayrollTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RemunerationPayrollTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RemunerationPayrollTypes_PayrollTypes_PayrollTypeId",
                        column: x => x.PayrollTypeId,
                        principalSchema: "Payroll",
                        principalTable: "PayrollTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RemunerationPayrollTypes_WageItems_WageItemId",
                        column: x => x.WageItemId,
                        principalSchema: "Payroll",
                        principalTable: "WageItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WageLevels",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkingDayTime = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WageLevels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkerFamilyInformations",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaternalName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaternalName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sex = table.Column<int>(type: "int", nullable: false),
                    Relationship = table.Column<int>(type: "int", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsAlive = table.Column<bool>(type: "bit", nullable: false),
                    HasDiscapacity = table.Column<bool>(type: "bit", nullable: false),
                    DniOtherDoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WorkerLaborInformationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerFamilyInformations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerFamilyInformations_WorkerLaborInformation_WorkerLaborInformationId",
                        column: x => x.WorkerLaborInformationId,
                        principalSchema: "Scale",
                        principalTable: "WorkerLaborInformation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkerRemunerations",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdministrativeTableId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WageItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartWorkingTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EndWorkingTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    WorkerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerRemunerations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerRemunerations_AdministrativeTables_AdministrativeTableId",
                        column: x => x.AdministrativeTableId,
                        principalSchema: "Payroll",
                        principalTable: "AdministrativeTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerRemunerations_WageItems_WageItemId",
                        column: x => x.WageItemId,
                        principalSchema: "Payroll",
                        principalTable: "WageItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerRemunerations_Workers_WorkerId",
                        column: x => x.WorkerId,
                        principalSchema: "Payroll",
                        principalTable: "Workers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerRemunerations_WorkingTerms_EndWorkingTermId",
                        column: x => x.EndWorkingTermId,
                        principalSchema: "Payroll",
                        principalTable: "WorkingTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerRemunerations_WorkingTerms_StartWorkingTermId",
                        column: x => x.StartWorkingTermId,
                        principalSchema: "Payroll",
                        principalTable: "WorkingTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkerTermPayrollDetails",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WageItemId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkingTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WorkerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerTermPayrollDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerTermPayrollDetails_WageItems_WageItemId",
                        column: x => x.WageItemId,
                        principalSchema: "Payroll",
                        principalTable: "WageItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerTermPayrollDetails_Workers_WorkerId",
                        column: x => x.WorkerId,
                        principalSchema: "Payroll",
                        principalTable: "Workers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerTermPayrollDetails_WorkingTerms_WorkingTermId",
                        column: x => x.WorkingTermId,
                        principalSchema: "Payroll",
                        principalTable: "WorkingTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkShifts",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Tolerance = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkShifts", x => x.Id);
                    table.UniqueConstraint("AK_WorkShifts_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "EnrollmentFeeDetailTemplates",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnrollmentFeeTemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FeeNumber = table.Column<int>(type: "int", nullable: false),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnrollmentFeeDetailTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnrollmentFeeDetailTemplates_EnrollmentFeeTemplates_EnrollmentFeeTemplateId",
                        column: x => x.EnrollmentFeeTemplateId,
                        principalSchema: "Enrollment",
                        principalTable: "EnrollmentFeeTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Workers_PayrollTypeId",
                schema: "Payroll",
                table: "Workers",
                column: "PayrollTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_ServerTypeId",
                schema: "Payroll",
                table: "Workers",
                column: "ServerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_SituationId",
                schema: "Payroll",
                table: "Workers",
                column: "SituationId");

            migrationBuilder.CreateIndex(
                name: "IX_WageItems_AdministrativeTableId",
                schema: "Payroll",
                table: "WageItems",
                column: "AdministrativeTableId");

            migrationBuilder.CreateIndex(
                name: "IX_WageItems_PayrollConceptId",
                schema: "Payroll",
                table: "WageItems",
                column: "PayrollConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_EnrollmentFeeId",
                schema: "Generals",
                table: "Students",
                column: "EnrollmentFeeId");

            migrationBuilder.CreateIndex(
                name: "IX_PrivateManagementPensionFunds_AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                column: "AdministrativeTableId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFeeDetails_TermId",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_EmployerMaintenances_ConceptTypeId",
                schema: "Payroll",
                table: "EmployerMaintenances",
                column: "ConceptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFeeDetailTemplates_EnrollmentFeeTemplateId",
                schema: "Enrollment",
                table: "EnrollmentFeeDetailTemplates",
                column: "EnrollmentFeeTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFeeTerms_CampusId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms",
                column: "CampusId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFeeTerms_CareerId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFeeTerms_ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms",
                column: "ConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFeeTerms_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms",
                column: "StudentScaleId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFeeTerms_TermId",
                schema: "Enrollment",
                table: "EnrollmentFeeTerms",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_RemunerationMaintenances_ConceptTypeId",
                schema: "Payroll",
                table: "RemunerationMaintenances",
                column: "ConceptTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RemunerationMaintenances_ServerTypeId",
                schema: "Payroll",
                table: "RemunerationMaintenances",
                column: "ServerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RemunerationPayrollTypes_PayrollTypeId",
                schema: "Payroll",
                table: "RemunerationPayrollTypes",
                column: "PayrollTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_RemunerationPayrollTypes_WageItemId",
                schema: "Payroll",
                table: "RemunerationPayrollTypes",
                column: "WageItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerFamilyInformations_WorkerLaborInformationId",
                schema: "Scale",
                table: "WorkerFamilyInformations",
                column: "WorkerLaborInformationId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerRemunerations_AdministrativeTableId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                column: "AdministrativeTableId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerRemunerations_EndWorkingTermId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                column: "EndWorkingTermId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerRemunerations_StartWorkingTermId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                column: "StartWorkingTermId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerRemunerations_WageItemId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                column: "WageItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerRemunerations_WorkerId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                column: "WorkerId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerTermPayrollDetails_WageItemId",
                schema: "Payroll",
                table: "WorkerTermPayrollDetails",
                column: "WageItemId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerTermPayrollDetails_WorkerId",
                schema: "Payroll",
                table: "WorkerTermPayrollDetails",
                column: "WorkerId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerTermPayrollDetails_WorkingTermId",
                schema: "Payroll",
                table: "WorkerTermPayrollDetails",
                column: "WorkingTermId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFeeDetails_Terms_TermId",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_EnrollmentFeeTerms_EnrollmentFeeTermId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "EnrollmentFeeTermId",
                principalSchema: "Enrollment",
                principalTable: "EnrollmentFeeTerms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_StudentScales_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "StudentScaleId",
                principalSchema: "Generals",
                principalTable: "StudentScales",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PrivateManagementPensionFunds_AdministrativeTables_AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                column: "AdministrativeTableId",
                principalSchema: "Payroll",
                principalTable: "AdministrativeTables",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_EnrollmentFees_EnrollmentFeeId",
                schema: "Generals",
                table: "Students",
                column: "EnrollmentFeeId",
                principalSchema: "Enrollment",
                principalTable: "EnrollmentFees",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WageItems_AdministrativeTables_AdministrativeTableId",
                schema: "Payroll",
                table: "WageItems",
                column: "AdministrativeTableId",
                principalSchema: "Payroll",
                principalTable: "AdministrativeTables",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WageItems_PayrollConcepts_PayrollConceptId",
                schema: "Payroll",
                table: "WageItems",
                column: "PayrollConceptId",
                principalSchema: "Payroll",
                principalTable: "PayrollConcepts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_AdministrativeTables_ServerTypeId",
                schema: "Payroll",
                table: "Workers",
                column: "ServerTypeId",
                principalSchema: "Payroll",
                principalTable: "AdministrativeTables",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_AdministrativeTables_SituationId",
                schema: "Payroll",
                table: "Workers",
                column: "SituationId",
                principalSchema: "Payroll",
                principalTable: "AdministrativeTables",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_PayrollTypes_PayrollTypeId",
                schema: "Payroll",
                table: "Workers",
                column: "PayrollTypeId",
                principalSchema: "Payroll",
                principalTable: "PayrollTypes",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFeeDetails_Terms_TermId",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_EnrollmentFeeTerms_EnrollmentFeeTermId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_StudentScales_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_PrivateManagementPensionFunds_AdministrativeTables_AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_EnrollmentFees_EnrollmentFeeId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_WageItems_AdministrativeTables_AdministrativeTableId",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_WageItems_PayrollConcepts_PayrollConceptId",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_AdministrativeTables_ServerTypeId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_AdministrativeTables_SituationId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_PayrollTypes_PayrollTypeId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropTable(
                name: "EmployerMaintenances",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "EnrollmentFeeDetailTemplates",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "EnrollmentFeeTerms",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "PayrollConcepts",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "RemunerationMaintenances",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "RemunerationPayrollTypes",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "WageLevels",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "WorkerFamilyInformations",
                schema: "Scale");

            migrationBuilder.DropTable(
                name: "WorkerRemunerations",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "WorkerTermPayrollDetails",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "WorkShifts",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "EnrollmentFeeTemplates",
                schema: "Enrollment");

            migrationBuilder.DropIndex(
                name: "IX_Workers_PayrollTypeId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_ServerTypeId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_SituationId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_WageItems_AdministrativeTableId",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropIndex(
                name: "IX_WageItems_PayrollConceptId",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropIndex(
                name: "IX_Students_EnrollmentFeeId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_PrivateManagementPensionFunds_AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentFeeDetails_TermId",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails");

            migrationBuilder.DropColumn(
                name: "PayrollTypeId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "ServerTypeId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "SituationId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "MaxStudyLevel",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "AdministrativeTableId",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropColumn(
                name: "PayrollConceptId",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropColumn(
                name: "EnrollmentFeeId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "Commission",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "Contribution",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "InsurableAmount",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "Insurance",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Scale",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Scale",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Scale",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Scale",
                table: "Institutions");

            migrationBuilder.DropColumn(
                name: "EvaluationReportDate",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents");

            migrationBuilder.DropColumn(
                name: "Grade",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents");

            migrationBuilder.DropColumn(
                name: "Resolution",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents");

            migrationBuilder.DropColumn(
                name: "UrlFile",
                schema: "Intranet",
                table: "ExtracurricularActivityStudents");

            migrationBuilder.DropColumn(
                name: "Count",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "Total",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "Amount",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails");

            migrationBuilder.DropColumn(
                name: "FeeNumber",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails");

            migrationBuilder.DropColumn(
                name: "ContasoftConceptId",
                schema: "EconomicManagement",
                table: "Concepts");

            migrationBuilder.RenameColumn(
                name: "EnrollmentFeeTermId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                newName: "TermId");

            migrationBuilder.RenameIndex(
                name: "IX_EnrollmentFees_EnrollmentFeeTermId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                newName: "IX_EnrollmentFees_TermId");

            migrationBuilder.AddColumn<bool>(
                name: "FatherIsAlive",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "FatherMaternalName",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherName",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FatherPaternalName",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "MotherIsAlive",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MotherMaternalName",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherName",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotherPaternalName",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "Payroll",
                table: "WageItems",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "Payroll",
                table: "WageItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "Payroll",
                table: "WageItems",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AlterColumn<Guid>(
                name: "StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<byte>(
                name: "DebtPercentage",
                schema: "Enrollment",
                table: "EnrollmentFeeDetails",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateTable(
                name: "StudentEnrollmentFees",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                name: "WorkerChildrenInformations",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkerLaborInformationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Age = table.Column<int>(type: "int", nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DniOtherDoc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasDiscapacity = table.Column<bool>(type: "bit", nullable: false),
                    MaternalName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaternalName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sex = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerChildrenInformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerChildrenInformation_WorkerLaborInformation_WorkerLaborInformationId",
                        column: x => x.WorkerLaborInformationId,
                        principalSchema: "Scale",
                        principalTable: "WorkerLaborInformation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFees_CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "CampusId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFees_CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFees_ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "ConceptId");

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
                name: "IX_WorkerChildrenInformation_WorkerLaborInformationId",
                schema: "Scale",
                table: "WorkerChildrenInformations",
                column: "WorkerLaborInformationId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_Campuses_CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "CampusId",
                principalSchema: "Enrollment",
                principalTable: "Campuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_Careers_CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_Concepts_ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "ConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_StudentScales_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "StudentScaleId",
                principalSchema: "Generals",
                principalTable: "StudentScales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_Terms_TermId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
