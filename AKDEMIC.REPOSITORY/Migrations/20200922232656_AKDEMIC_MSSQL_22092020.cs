using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_22092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "PettyCashId",
                schema: "Intranet",
                table: "Invoices",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSummaries_CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries",
                column: "CurriculumId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicSummaries_Curriculums_CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries",
                column: "CurriculumId",
                principalSchema: "Enrollment",
                principalTable: "Curriculums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSummaries_Curriculums_CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropIndex(
                name: "IX_AcademicSummaries_CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.AlterColumn<Guid>(
                name: "PettyCashId",
                schema: "Intranet",
                table: "Invoices",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);
        }
    }
}
