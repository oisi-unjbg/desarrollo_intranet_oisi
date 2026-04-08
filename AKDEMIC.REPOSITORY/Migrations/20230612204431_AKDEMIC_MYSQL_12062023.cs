using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MYSQL_12062023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Countries_BirthCountryId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Countries_ResidenceCountryId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Departments_BirthDepartmentId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Departments_ResidenceDepartmentId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Districts_BirthDistrictId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Districts_ResidenceDistrictId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Provinces_BirthProvinceId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_Provinces_ResidenceProvinceId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkAreas_WorkAreaId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkerCapPositions_WorkerCapPositionId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkerLaborCategories_WorkerLaborCategoryId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkerLaborConditions_WorkerLaborConditionId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkerLaborRegimes_WorkerLaborRegimeId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkerManagementPositions_WorkerManagementPositionId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkerOcupations_WorkerOcupationId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkerPersonalDocuments_WorkerPersonalDocumentsId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkerPositionClassifications_WorkerPositionClassificationId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_BirthCountryId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_BirthDepartmentId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_BirthDistrictId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_BirthProvinceId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_ResidenceCountryId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_ResidenceDepartmentId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_ResidenceDistrictId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_ResidenceProvinceId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_WorkerCapPositionId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_WorkerLaborCategoryId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_WorkerLaborConditionId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_WorkerLaborRegimeId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_WorkerManagementPositionId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_WorkerPersonalDocumentsId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_Workers_WorkerPositionClassificationId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "Address",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "BirthCountryId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "BirthDate",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "BirthDepartmentId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "BirthDistrictId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "BirthProvinceId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "CivilStatus",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "Dni",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "Document",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "DocumentType",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "LaborType",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "MaternalSurname",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "PaternalSurname",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "ResidenceCountryId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "ResidenceDepartmentId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "ResidenceDistrictId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "ResidenceProvinceId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "RetirementSystem",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "Sex",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkerCapPositionId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkerLaborCategoryId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkerLaborConditionId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkerLaborRegimeId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkerManagementPositionId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkerPersonalDocumentsId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "WorkerPositionClassificationId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.RenameColumn(
                name: "Picture",
                schema: "Payroll",
                table: "Workers",
                newName: "UpdatedBy");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                schema: "Payroll",
                table: "Workers",
                newName: "CreatedBy");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Payroll",
                table: "WorkingTerms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Payroll",
                table: "WorkingTerms",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsExtraTerm",
                schema: "Payroll",
                table: "WorkingTerms",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "MonthNumber",
                schema: "Payroll",
                table: "WorkingTerms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "Payroll",
                table: "WorkingTerms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Payroll",
                table: "WorkingTerms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Payroll",
                table: "WorkingTerms",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkerOcupationId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkAreaId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Payroll",
                table: "Workers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Payroll",
                table: "Workers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "AdmissionState",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublicSector",
                schema: "Generals",
                table: "ExternalUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "Number",
                schema: "AcademicExchange",
                table: "AeGeneralFiles",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateTable(
                name: "AdministrativeTables",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdministrativeTables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExchangeRates",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    SalePrice = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExchangeRates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ResearchPerYears",
                schema: "Indicators",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    PublishedResearch = table.Column<int>(type: "int", nullable: false),
                    TotalInvestigations = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearchPerYears", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkAreas_WorkAreaId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkAreaId",
                principalSchema: "Payroll",
                principalTable: "WorkAreas",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkerOcupations_WorkerOcupationId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerOcupationId",
                principalSchema: "Payroll",
                principalTable: "WorkerOcupations",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkAreas_WorkAreaId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropForeignKey(
                name: "FK_Workers_WorkerOcupations_WorkerOcupationId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropTable(
                name: "AdministrativeTables",
                schema: "Payroll");

            migrationBuilder.DropTable(
                name: "ExchangeRates",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "ResearchPerYears",
                schema: "Indicators");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Payroll",
                table: "WorkingTerms");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Payroll",
                table: "WorkingTerms");

            migrationBuilder.DropColumn(
                name: "IsExtraTerm",
                schema: "Payroll",
                table: "WorkingTerms");

            migrationBuilder.DropColumn(
                name: "MonthNumber",
                schema: "Payroll",
                table: "WorkingTerms");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "Payroll",
                table: "WorkingTerms");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Payroll",
                table: "WorkingTerms");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Payroll",
                table: "WorkingTerms");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropColumn(
                name: "AdmissionState",
                schema: "Preuniversitary",
                table: "PreuniversitaryPostulants");

            migrationBuilder.DropColumn(
                name: "IsPublicSector",
                schema: "Generals",
                table: "ExternalUsers");

            migrationBuilder.DropColumn(
                name: "Number",
                schema: "AcademicExchange",
                table: "AeGeneralFiles");

            migrationBuilder.RenameColumn(
                name: "UpdatedBy",
                schema: "Payroll",
                table: "Workers",
                newName: "Picture");

            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                schema: "Payroll",
                table: "Workers",
                newName: "PhoneNumber");

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkerOcupationId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkAreaId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                schema: "Payroll",
                table: "Workers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BirthCountryId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "BirthDate",
                schema: "Payroll",
                table: "Workers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "BirthDepartmentId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BirthDistrictId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BirthProvinceId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "CivilStatus",
                schema: "Payroll",
                table: "Workers",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "Payroll",
                table: "Workers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Dni",
                schema: "Payroll",
                table: "Workers",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Document",
                schema: "Payroll",
                table: "Workers",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "DocumentType",
                schema: "Payroll",
                table: "Workers",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "Payroll",
                table: "Workers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "LaborType",
                schema: "Payroll",
                table: "Workers",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaternalSurname",
                schema: "Payroll",
                table: "Workers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Payroll",
                table: "Workers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaternalSurname",
                schema: "Payroll",
                table: "Workers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ResidenceCountryId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ResidenceDepartmentId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ResidenceDistrictId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ResidenceProvinceId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RetirementSystem",
                schema: "Payroll",
                table: "Workers",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Sex",
                schema: "Payroll",
                table: "Workers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "WorkerCapPositionId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WorkerLaborCategoryId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WorkerLaborConditionId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WorkerLaborRegimeId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WorkerManagementPositionId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WorkerPersonalDocumentsId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "WorkerPositionClassificationId",
                schema: "Payroll",
                table: "Workers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Workers_BirthCountryId",
                schema: "Payroll",
                table: "Workers",
                column: "BirthCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_BirthDepartmentId",
                schema: "Payroll",
                table: "Workers",
                column: "BirthDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_BirthDistrictId",
                schema: "Payroll",
                table: "Workers",
                column: "BirthDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_BirthProvinceId",
                schema: "Payroll",
                table: "Workers",
                column: "BirthProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_ResidenceCountryId",
                schema: "Payroll",
                table: "Workers",
                column: "ResidenceCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_ResidenceDepartmentId",
                schema: "Payroll",
                table: "Workers",
                column: "ResidenceDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_ResidenceDistrictId",
                schema: "Payroll",
                table: "Workers",
                column: "ResidenceDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_ResidenceProvinceId",
                schema: "Payroll",
                table: "Workers",
                column: "ResidenceProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_WorkerCapPositionId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerCapPositionId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_WorkerLaborCategoryId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerLaborCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_WorkerLaborConditionId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerLaborConditionId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_WorkerLaborRegimeId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerLaborRegimeId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_WorkerManagementPositionId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerManagementPositionId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_WorkerPersonalDocumentsId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerPersonalDocumentsId");

            migrationBuilder.CreateIndex(
                name: "IX_Workers_WorkerPositionClassificationId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerPositionClassificationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Countries_BirthCountryId",
                schema: "Payroll",
                table: "Workers",
                column: "BirthCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Countries_ResidenceCountryId",
                schema: "Payroll",
                table: "Workers",
                column: "ResidenceCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Departments_BirthDepartmentId",
                schema: "Payroll",
                table: "Workers",
                column: "BirthDepartmentId",
                principalSchema: "Generals",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Departments_ResidenceDepartmentId",
                schema: "Payroll",
                table: "Workers",
                column: "ResidenceDepartmentId",
                principalSchema: "Generals",
                principalTable: "Departments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Districts_BirthDistrictId",
                schema: "Payroll",
                table: "Workers",
                column: "BirthDistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Districts_ResidenceDistrictId",
                schema: "Payroll",
                table: "Workers",
                column: "ResidenceDistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Provinces_BirthProvinceId",
                schema: "Payroll",
                table: "Workers",
                column: "BirthProvinceId",
                principalSchema: "Generals",
                principalTable: "Provinces",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_Provinces_ResidenceProvinceId",
                schema: "Payroll",
                table: "Workers",
                column: "ResidenceProvinceId",
                principalSchema: "Generals",
                principalTable: "Provinces",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkAreas_WorkAreaId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkAreaId",
                principalSchema: "Payroll",
                principalTable: "WorkAreas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkerCapPositions_WorkerCapPositionId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerCapPositionId",
                principalSchema: "Scale",
                principalTable: "WorkerCapPositions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkerLaborCategories_WorkerLaborCategoryId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerLaborCategoryId",
                principalSchema: "Scale",
                principalTable: "WorkerLaborCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkerLaborConditions_WorkerLaborConditionId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerLaborConditionId",
                principalSchema: "Scale",
                principalTable: "WorkerLaborConditions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkerLaborRegimes_WorkerLaborRegimeId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerLaborRegimeId",
                principalSchema: "Scale",
                principalTable: "WorkerLaborRegimes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkerManagementPositions_WorkerManagementPositionId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerManagementPositionId",
                principalSchema: "Scale",
                principalTable: "WorkerManagementPositions",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkerOcupations_WorkerOcupationId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerOcupationId",
                principalSchema: "Payroll",
                principalTable: "WorkerOcupations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkerPersonalDocuments_WorkerPersonalDocumentsId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerPersonalDocumentsId",
                principalSchema: "Scale",
                principalTable: "WorkerPersonalDocuments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Workers_WorkerPositionClassifications_WorkerPositionClassificationId",
                schema: "Payroll",
                table: "Workers",
                column: "WorkerPositionClassificationId",
                principalSchema: "Scale",
                principalTable: "WorkerPositionClassifications",
                principalColumn: "Id");
        }
    }
}
