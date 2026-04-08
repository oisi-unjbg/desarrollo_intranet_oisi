using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_08042021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditNotes_Clients_ClientId",
                schema: "EconomicManagement",
                table: "CreditNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Clients_ClientId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_ClientId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_CreditNotes_ClientId",
                schema: "EconomicManagement",
                table: "CreditNotes");

            migrationBuilder.DropColumn(
                name: "ClientId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "ClientId",
                schema: "EconomicManagement",
                table: "CreditNotes");

            migrationBuilder.AddColumn<string>(
                name: "ExternalUrl",
                schema: "Portal",
                table: "TransparencyResearchProjects",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLink",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLink",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLink",
                schema: "Portal",
                table: "TransparencyPortalRegulations",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLink",
                schema: "Portal",
                table: "SessionRecordFiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLink",
                schema: "Portal",
                table: "InstitutionalActivityFiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLink",
                schema: "Portal",
                table: "FinancialStatementFiles",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsLink",
                schema: "Portal",
                table: "FinancialExecutionDetails",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalUserId",
                schema: "Intranet",
                table: "Invoices",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SurveyLink",
                schema: "InterestGroup",
                table: "InterestGroupSurveys",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "InterestGroup",
                table: "InterestGroupSurveys",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "InterestGroup",
                table: "Conferences",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AlterColumn<string>(
                name: "PaternalSurname",
                schema: "Generals",
                table: "ExternalUsers",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "MaternalSurname",
                schema: "Generals",
                table: "ExternalUsers",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                schema: "Generals",
                table: "ExternalUsers",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(8)",
                oldMaxLength: 8);

            migrationBuilder.AddColumn<string>(
                name: "BusinessName",
                schema: "Generals",
                table: "ExternalUsers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullName",
                schema: "Generals",
                table: "ExternalUsers",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BankIdentifier",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalUserId",
                schema: "EconomicManagement",
                table: "CreditNotes",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Payments_BankIdentifier",
                schema: "EconomicManagement",
                table: "Payments",
                column: "BankIdentifier");

            migrationBuilder.CreateTable(
                name: "SubstituteExamCorrections",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    SubstituteExamId = table.Column<Guid>(nullable: false),
                    TeacherId = table.Column<string>(nullable: true),
                    NewGrade = table.Column<decimal>(nullable: false),
                    OldGrade = table.Column<decimal>(nullable: false),
                    State = table.Column<int>(nullable: false),
                    CreatorIP = table.Column<string>(nullable: true),
                    Observations = table.Column<string>(nullable: true),
                    FilePath = table.Column<string>(nullable: true),
                    ToPay = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubstituteExamCorrections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubstituteExamCorrections_SubstituteExams_SubstituteExamId",
                        column: x => x.SubstituteExamId,
                        principalSchema: "Intranet",
                        principalTable: "SubstituteExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubstituteExamCorrections_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Directives",
                schema: "Portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    IsLink = table.Column<bool>(nullable: false),
                    Path = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Directives", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TransparencyPortalGeneralFiles",
                schema: "Portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TransparencyPortalGeneralId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    IsLink = table.Column<bool>(nullable: false),
                    Path = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransparencyPortalGeneralFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransparencyPortalGeneralFiles_TransparencyPortalGenerals_TransparencyPortalGeneralId",
                        column: x => x.TransparencyPortalGeneralId,
                        principalSchema: "Portal",
                        principalTable: "TransparencyPortalGenerals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransparencyScholarships",
                schema: "Portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Title = table.Column<string>(nullable: true),
                    Url = table.Column<string>(nullable: true),
                    IsFile = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransparencyScholarships", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_ExternalUserId",
                schema: "Intranet",
                table: "Invoices",
                column: "ExternalUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_ExternalUserId",
                schema: "EconomicManagement",
                table: "CreditNotes",
                column: "ExternalUserId");

            migrationBuilder.CreateIndex(
                name: "IX_SubstituteExamCorrections_SubstituteExamId",
                schema: "Intranet",
                table: "SubstituteExamCorrections",
                column: "SubstituteExamId");

            migrationBuilder.CreateIndex(
                name: "IX_SubstituteExamCorrections_TeacherId",
                schema: "Intranet",
                table: "SubstituteExamCorrections",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TransparencyPortalGeneralFiles_TransparencyPortalGeneralId",
                schema: "Portal",
                table: "TransparencyPortalGeneralFiles",
                column: "TransparencyPortalGeneralId");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditNotes_ExternalUsers_ExternalUserId",
                schema: "EconomicManagement",
                table: "CreditNotes",
                column: "ExternalUserId",
                principalSchema: "Generals",
                principalTable: "ExternalUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_ExternalUsers_ExternalUserId",
                schema: "Intranet",
                table: "Invoices",
                column: "ExternalUserId",
                principalSchema: "Generals",
                principalTable: "ExternalUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CreditNotes_ExternalUsers_ExternalUserId",
                schema: "EconomicManagement",
                table: "CreditNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_ExternalUsers_ExternalUserId",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropTable(
                name: "SubstituteExamCorrections",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "Directives",
                schema: "Portal");

            migrationBuilder.DropTable(
                name: "TransparencyPortalGeneralFiles",
                schema: "Portal");

            migrationBuilder.DropTable(
                name: "TransparencyScholarships",
                schema: "Portal");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_ExternalUserId",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Payments_BankIdentifier",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_CreditNotes_ExternalUserId",
                schema: "EconomicManagement",
                table: "CreditNotes");

            migrationBuilder.DropColumn(
                name: "ExternalUrl",
                schema: "Portal",
                table: "TransparencyResearchProjects");

            migrationBuilder.DropColumn(
                name: "IsLink",
                schema: "Portal",
                table: "TransparencyResearchProjectFiles");

            migrationBuilder.DropColumn(
                name: "IsLink",
                schema: "Portal",
                table: "TransparencyPublicInformationFiles");

            migrationBuilder.DropColumn(
                name: "IsLink",
                schema: "Portal",
                table: "TransparencyPortalRegulations");

            migrationBuilder.DropColumn(
                name: "IsLink",
                schema: "Portal",
                table: "SessionRecordFiles");

            migrationBuilder.DropColumn(
                name: "IsLink",
                schema: "Portal",
                table: "InstitutionalActivityFiles");

            migrationBuilder.DropColumn(
                name: "IsLink",
                schema: "Portal",
                table: "FinancialStatementFiles");

            migrationBuilder.DropColumn(
                name: "IsLink",
                schema: "Portal",
                table: "FinancialExecutionDetails");

            migrationBuilder.DropColumn(
                name: "ExternalUserId",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "SurveyLink",
                schema: "InterestGroup",
                table: "InterestGroupSurveys");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "InterestGroup",
                table: "InterestGroupSurveys");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "InterestGroup",
                table: "Conferences");

            migrationBuilder.DropColumn(
                name: "BusinessName",
                schema: "Generals",
                table: "ExternalUsers");

            migrationBuilder.DropColumn(
                name: "FullName",
                schema: "Generals",
                table: "ExternalUsers");

            migrationBuilder.DropColumn(
                name: "BankIdentifier",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "ExternalUserId",
                schema: "EconomicManagement",
                table: "CreditNotes");

            migrationBuilder.AlterColumn<string>(
                name: "PaternalSurname",
                schema: "Generals",
                table: "ExternalUsers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaternalSurname",
                schema: "Generals",
                table: "ExternalUsers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DocumentNumber",
                schema: "Generals",
                table: "ExternalUsers",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 200);

            migrationBuilder.AddColumn<Guid>(
                name: "ClientId",
                schema: "EconomicManagement",
                table: "Payments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ClientId",
                schema: "EconomicManagement",
                table: "CreditNotes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ClientId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_CreditNotes_ClientId",
                schema: "EconomicManagement",
                table: "CreditNotes",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_CreditNotes_Clients_ClientId",
                schema: "EconomicManagement",
                table: "CreditNotes",
                column: "ClientId",
                principalSchema: "EconomicManagement",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Clients_ClientId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "ClientId",
                principalSchema: "EconomicManagement",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
