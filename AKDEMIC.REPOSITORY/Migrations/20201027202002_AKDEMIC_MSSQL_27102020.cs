using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_27102020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "Index",
                schema: "Laurassia",
                table: "Contents",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "Order",
                schema: "Enrollment",
                table: "SectionCodes",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinishAt",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApplicationTermId",
                schema: "Admission",
                table: "Prospects",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "File",
                schema: "Admission",
                table: "Prospects",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Prospects_ApplicationTermId",
                schema: "Admission",
                table: "Prospects",
                column: "ApplicationTermId");

            migrationBuilder.CreateIndex(
                name: "IX_Prospects_ConceptId",
                schema: "Admission",
                table: "Prospects",
                column: "ConceptId");

            migrationBuilder.AddForeignKey(
                name: "FK_Prospects_ApplicationTerms_ApplicationTermId",
                schema: "Admission",
                table: "Prospects",
                column: "ApplicationTermId",
                principalSchema: "Admission",
                principalTable: "ApplicationTerms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Prospects_Concepts_ConceptId",
                schema: "Admission",
                table: "Prospects",
                column: "ConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Prospects_ApplicationTerms_ApplicationTermId",
                schema: "Admission",
                table: "Prospects");

            migrationBuilder.DropForeignKey(
                name: "FK_Prospects_Concepts_ConceptId",
                schema: "Admission",
                table: "Prospects");

            migrationBuilder.DropIndex(
                name: "IX_Prospects_ApplicationTermId",
                schema: "Admission",
                table: "Prospects");

            migrationBuilder.DropIndex(
                name: "IX_Prospects_ConceptId",
                schema: "Admission",
                table: "Prospects");

            migrationBuilder.DropColumn(
                name: "Index",
                schema: "Laurassia",
                table: "Contents");

            migrationBuilder.DropColumn(
                name: "Order",
                schema: "Enrollment",
                table: "SectionCodes");

            migrationBuilder.DropColumn(
                name: "FinishAt",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures");

            migrationBuilder.DropColumn(
                name: "ApplicationTermId",
                schema: "Admission",
                table: "Prospects");

            migrationBuilder.DropColumn(
                name: "File",
                schema: "Admission",
                table: "Prospects");
        }
    }
}
