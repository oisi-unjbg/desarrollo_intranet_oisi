using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_03092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstitutionalWelfareRecords_Terms_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareRecords");

            migrationBuilder.DropIndex(
                name: "IX_InstitutionalWelfareRecords_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareRecords");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "VoucherAmount",
                schema: "Intranet",
                table: "Invoices",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "VoucherDate",
                schema: "Intranet",
                table: "Invoices",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareAnswerByStudents",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<byte>(
                name: "UserIdentifier",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionalWelfareAnswerByStudents_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareAnswerByStudents",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstitutionalWelfareAnswerByStudents_Terms_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareAnswerByStudents",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstitutionalWelfareAnswerByStudents_Terms_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareAnswerByStudents");

            migrationBuilder.DropIndex(
                name: "IX_InstitutionalWelfareAnswerByStudents_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareAnswerByStudents");

            migrationBuilder.DropColumn(
                name: "VoucherAmount",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "VoucherDate",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareAnswerByStudents");

            migrationBuilder.DropColumn(
                name: "UserIdentifier",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareRecords",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionalWelfareRecords_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareRecords",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstitutionalWelfareRecords_Terms_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareRecords",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
