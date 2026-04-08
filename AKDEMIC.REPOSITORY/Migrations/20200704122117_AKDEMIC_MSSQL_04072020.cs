using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_04072020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Concept",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Choices",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Alternatives",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.AddColumn<Guid>(
                name: "ConceptId",
                schema: "Intranet",
                table: "InvoiceDetails",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CurrentAccountId",
                schema: "Intranet",
                table: "InvoiceDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Intranet",
                table: "InvoiceDetails",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDetails_ConceptId",
                schema: "Intranet",
                table: "InvoiceDetails",
                column: "ConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceDetails_CurrentAccountId",
                schema: "Intranet",
                table: "InvoiceDetails",
                column: "CurrentAccountId");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceDetails_Concepts_ConceptId",
                schema: "Intranet",
                table: "InvoiceDetails",
                column: "ConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceDetails_CurrentAccounts_CurrentAccountId",
                schema: "Intranet",
                table: "InvoiceDetails",
                column: "CurrentAccountId",
                principalSchema: "EconomicManagement",
                principalTable: "CurrentAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceDetails_Concepts_ConceptId",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceDetails_CurrentAccounts_CurrentAccountId",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceDetails_ConceptId",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceDetails_CurrentAccountId",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropColumn(
                name: "ConceptId",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropColumn(
                name: "CurrentAccountId",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Choices",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Alternatives",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 500);

            migrationBuilder.AddColumn<string>(
                name: "Concept",
                schema: "Intranet",
                table: "InvoiceDetails",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
