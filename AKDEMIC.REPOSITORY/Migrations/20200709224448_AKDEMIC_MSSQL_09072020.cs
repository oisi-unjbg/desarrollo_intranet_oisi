using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_09072020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SectionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceEvaluationUsers_SectionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                column: "SectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_PerformanceEvaluationUsers_Sections_SectionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                column: "SectionId",
                principalSchema: "Enrollment",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PerformanceEvaluationUsers_Sections_SectionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropIndex(
                name: "IX_PerformanceEvaluationUsers_SectionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropColumn(
                name: "SectionId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");
        }
    }
}
