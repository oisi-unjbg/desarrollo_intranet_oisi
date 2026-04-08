using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_07082023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployerMaintenances_AdministrativeTables_ConceptTypeId",
                schema: "Payroll",
                table: "EmployerMaintenances");

            migrationBuilder.DropForeignKey(
                name: "FK_PrivateManagementPensionFunds_AdministrativeTables_AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropForeignKey(
                name: "FK_RemunerationMaintenances_AdministrativeTables_ConceptTypeId",
                schema: "Payroll",
                table: "RemunerationMaintenances");

            migrationBuilder.DropForeignKey(
                name: "FK_WageItems_AdministrativeTables_AdministrativeTableId",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerRemunerations_AdministrativeTables_AdministrativeTableId",
                schema: "Payroll",
                table: "WorkerRemunerations");

            migrationBuilder.RenameColumn(
                name: "AdministrativeTableId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                newName: "ConceptTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkerRemunerations_AdministrativeTableId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                newName: "IX_WorkerRemunerations_ConceptTypeId");

            migrationBuilder.RenameColumn(
                name: "AdministrativeTableId",
                schema: "Payroll",
                table: "WageItems",
                newName: "ConceptTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_WageItems_AdministrativeTableId",
                schema: "Payroll",
                table: "WageItems",
                newName: "IX_WageItems_ConceptTypeId");

            migrationBuilder.RenameColumn(
                name: "Insurance",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "InsurancePercentage");

            migrationBuilder.RenameColumn(
                name: "Contribution",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "ContributionPercentage");

            migrationBuilder.RenameColumn(
                name: "Commission",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "CommissionPercentage");

            migrationBuilder.RenameColumn(
                name: "AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "ConceptTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_PrivateManagementPensionFunds_AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "IX_PrivateManagementPensionFunds_ConceptTypeId");

            migrationBuilder.AddColumn<string>(
                name: "Abbreviation",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Abbreviation",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Abbreviation",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "ExamScore",
                schema: "Intranet",
                table: "SubstituteExams",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Payroll",
                table: "RemunerationMaintenances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Payroll",
                table: "RemunerationMaintenances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Payroll",
                table: "RemunerationMaintenances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Payroll",
                table: "RemunerationMaintenances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "AnnualCommissionPercentage",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Payroll",
                table: "EmployerMaintenances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Payroll",
                table: "EmployerMaintenances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Payroll",
                table: "EmployerMaintenances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Payroll",
                table: "EmployerMaintenances",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ConceptTypes",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDiscount = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConceptTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrivateManagementPensionFundHistories",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommissionPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AnnualCommissionPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InsurancePercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContributionPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InsurableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TermCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PrivateManagementPensionFundId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrivateManagementPensionFundHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrivateManagementPensionFundHistories_PrivateManagementPensionFunds_PrivateManagementPensionFundId",
                        column: x => x.PrivateManagementPensionFundId,
                        principalSchema: "Scale",
                        principalTable: "PrivateManagementPensionFunds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrivateManagementPensionFundHistories_PrivateManagementPensionFundId",
                schema: "Scale",
                table: "PrivateManagementPensionFundHistories",
                column: "PrivateManagementPensionFundId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployerMaintenances_ConceptTypes_ConceptTypeId",
                schema: "Payroll",
                table: "EmployerMaintenances",
                column: "ConceptTypeId",
                principalSchema: "Payroll",
                principalTable: "ConceptTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrivateManagementPensionFunds_ConceptTypes_ConceptTypeId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                column: "ConceptTypeId",
                principalSchema: "Payroll",
                principalTable: "ConceptTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RemunerationMaintenances_ConceptTypes_ConceptTypeId",
                schema: "Payroll",
                table: "RemunerationMaintenances",
                column: "ConceptTypeId",
                principalSchema: "Payroll",
                principalTable: "ConceptTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WageItems_ConceptTypes_ConceptTypeId",
                schema: "Payroll",
                table: "WageItems",
                column: "ConceptTypeId",
                principalSchema: "Payroll",
                principalTable: "ConceptTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerRemunerations_ConceptTypes_ConceptTypeId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                column: "ConceptTypeId",
                principalSchema: "Payroll",
                principalTable: "ConceptTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployerMaintenances_ConceptTypes_ConceptTypeId",
                schema: "Payroll",
                table: "EmployerMaintenances");

            migrationBuilder.DropForeignKey(
                name: "FK_PrivateManagementPensionFunds_ConceptTypes_ConceptTypeId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropForeignKey(
                name: "FK_RemunerationMaintenances_ConceptTypes_ConceptTypeId",
                schema: "Payroll",
                table: "RemunerationMaintenances");

            migrationBuilder.DropForeignKey(
                name: "FK_WageItems_ConceptTypes_ConceptTypeId",
                schema: "Payroll",
                table: "WageItems");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerRemunerations_ConceptTypes_ConceptTypeId",
                schema: "Payroll",
                table: "WorkerRemunerations");

            migrationBuilder.DropTable(
                name: "ConceptTypes",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "PrivateManagementPensionFundHistories",
                schema: "Scale");

            migrationBuilder.DropColumn(
                name: "Abbreviation",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropColumn(
                name: "Abbreviation",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropColumn(
                name: "Abbreviation",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Payroll",
                table: "RemunerationMaintenances");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Payroll",
                table: "RemunerationMaintenances");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Payroll",
                table: "RemunerationMaintenances");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Payroll",
                table: "RemunerationMaintenances");

            migrationBuilder.DropColumn(
                name: "AnnualCommissionPercentage",
                schema: "Scale",
                table: "PrivateManagementPensionFunds");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Payroll",
                table: "EmployerMaintenances");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Payroll",
                table: "EmployerMaintenances");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Payroll",
                table: "EmployerMaintenances");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Payroll",
                table: "EmployerMaintenances");

            migrationBuilder.RenameColumn(
                name: "ConceptTypeId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                newName: "AdministrativeTableId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkerRemunerations_ConceptTypeId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                newName: "IX_WorkerRemunerations_AdministrativeTableId");

            migrationBuilder.RenameColumn(
                name: "ConceptTypeId",
                schema: "Payroll",
                table: "WageItems",
                newName: "AdministrativeTableId");

            migrationBuilder.RenameIndex(
                name: "IX_WageItems_ConceptTypeId",
                schema: "Payroll",
                table: "WageItems",
                newName: "IX_WageItems_AdministrativeTableId");

            migrationBuilder.RenameColumn(
                name: "InsurancePercentage",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "Insurance");

            migrationBuilder.RenameColumn(
                name: "ContributionPercentage",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "Contribution");

            migrationBuilder.RenameColumn(
                name: "ConceptTypeId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "AdministrativeTableId");

            migrationBuilder.RenameColumn(
                name: "CommissionPercentage",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "Commission");

            migrationBuilder.RenameIndex(
                name: "IX_PrivateManagementPensionFunds_ConceptTypeId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                newName: "IX_PrivateManagementPensionFunds_AdministrativeTableId");

            migrationBuilder.AlterColumn<int>(
                name: "ExamScore",
                schema: "Intranet",
                table: "SubstituteExams",
                type: "int",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployerMaintenances_AdministrativeTables_ConceptTypeId",
                schema: "Payroll",
                table: "EmployerMaintenances",
                column: "ConceptTypeId",
                principalSchema: "Payroll",
                principalTable: "AdministrativeTables",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrivateManagementPensionFunds_AdministrativeTables_AdministrativeTableId",
                schema: "Scale",
                table: "PrivateManagementPensionFunds",
                column: "AdministrativeTableId",
                principalSchema: "Payroll",
                principalTable: "AdministrativeTables",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RemunerationMaintenances_AdministrativeTables_ConceptTypeId",
                schema: "Payroll",
                table: "RemunerationMaintenances",
                column: "ConceptTypeId",
                principalSchema: "Payroll",
                principalTable: "AdministrativeTables",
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
                name: "FK_WorkerRemunerations_AdministrativeTables_AdministrativeTableId",
                schema: "Payroll",
                table: "WorkerRemunerations",
                column: "AdministrativeTableId",
                principalSchema: "Payroll",
                principalTable: "AdministrativeTables",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
