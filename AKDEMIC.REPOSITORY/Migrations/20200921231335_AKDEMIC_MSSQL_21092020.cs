using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_21092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<decimal>(
                name: "Num",
                schema: "Laurassia",
                table: "VExamDetails",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Min",
                schema: "Laurassia",
                table: "Variables",
                type: "decimal(10, 4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Max",
                schema: "Laurassia",
                table: "Variables",
                type: "decimal(10, 4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Error",
                schema: "Laurassia",
                table: "Numbers",
                type: "decimal(10, 4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Answer",
                schema: "Laurassia",
                table: "Numbers",
                type: "decimal(10,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Min",
                schema: "Laurassia",
                table: "Calculateds",
                type: "decimal(10, 4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Max",
                schema: "Laurassia",
                table: "Calculateds",
                type: "decimal(10, 4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Error",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                type: "decimal(10, 4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Calification",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                type: "decimal(10, 4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Num",
                schema: "Laurassia",
                table: "VExamDetails",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Min",
                schema: "Laurassia",
                table: "Variables",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10, 4)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Max",
                schema: "Laurassia",
                table: "Variables",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10, 4)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Error",
                schema: "Laurassia",
                table: "Numbers",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10, 4)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Answer",
                schema: "Laurassia",
                table: "Numbers",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,4)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Min",
                schema: "Laurassia",
                table: "Calculateds",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10, 4)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Max",
                schema: "Laurassia",
                table: "Calculateds",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10, 4)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Error",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10, 4)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Calification",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10, 4)");

            migrationBuilder.AddColumn<Guid>(
                name: "CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries",
                type: "uniqueidentifier",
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
    }
}
