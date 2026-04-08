using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_27082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareRecords",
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

        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
