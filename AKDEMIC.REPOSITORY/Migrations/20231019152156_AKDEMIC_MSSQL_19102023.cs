using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_19102023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Workers_UserId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.AddColumn<string>(
                name: "FilePath",
                schema: "Intranet",
                table: "EvaluationReports",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InvoiceId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Intranet",
                table: "Announcements",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Intranet",
                table: "Announcements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "WorkerBeneficiaries",
                schema: "Payroll",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartWorkingTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EndWorkingTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WorkerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerBeneficiaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerBeneficiaries_Workers_WorkerId",
                        column: x => x.WorkerId,
                        principalSchema: "Payroll",
                        principalTable: "Workers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerBeneficiaries_WorkingTerms_EndWorkingTermId",
                        column: x => x.EndWorkingTermId,
                        principalSchema: "Payroll",
                        principalTable: "WorkingTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerBeneficiaries_WorkingTerms_StartWorkingTermId",
                        column: x => x.StartWorkingTermId,
                        principalSchema: "Payroll",
                        principalTable: "WorkingTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Workers_UserId",
                schema: "Payroll",
                table: "Workers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CardPaymentHeaders_InvoiceId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                column: "InvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerBeneficiaries_EndWorkingTermId",
                schema: "Payroll",
                table: "WorkerBeneficiaries",
                column: "EndWorkingTermId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerBeneficiaries_StartWorkingTermId",
                schema: "Payroll",
                table: "WorkerBeneficiaries",
                column: "StartWorkingTermId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerBeneficiaries_WorkerId",
                schema: "Payroll",
                table: "WorkerBeneficiaries",
                column: "WorkerId");

            migrationBuilder.AddForeignKey(
                name: "FK_CardPaymentHeaders_Invoices_InvoiceId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                column: "InvoiceId",
                principalSchema: "Intranet",
                principalTable: "Invoices",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardPaymentHeaders_Invoices_InvoiceId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropTable(
                name: "WorkerBeneficiaries",
                schema: "Payroll");

            migrationBuilder.DropIndex(
                name: "IX_Workers_UserId",
                schema: "Payroll",
                table: "Workers");

            migrationBuilder.DropIndex(
                name: "IX_CardPaymentHeaders_InvoiceId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "FilePath",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropColumn(
                name: "InvoiceId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                schema: "Intranet",
                table: "Announcements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Intranet",
                table: "Announcements",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Workers_UserId",
                schema: "Payroll",
                table: "Workers",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");
        }
    }
}
