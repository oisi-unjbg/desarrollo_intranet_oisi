using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_19092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                schema: "Generals",
                table: "RecordHistoryObservations");

            migrationBuilder.AddColumn<Guid>(
                name: "CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstEnrollmentDate",
                schema: "Generals",
                table: "Students",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FirstEnrollmentTermId",
                schema: "Generals",
                table: "Students",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RecordHistoryStatus",
                schema: "Generals",
                table: "RecordHistoryObservations",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "Generals",
                table: "RecordHistories",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSummaries_CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries",
                column: "CurriculumId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_FirstEnrollmentTermId",
                schema: "Generals",
                table: "Students",
                column: "FirstEnrollmentTermId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Terms_FirstEnrollmentTermId",
                schema: "Generals",
                table: "Students",
                column: "FirstEnrollmentTermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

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
                name: "FK_Students_Terms_FirstEnrollmentTermId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSummaries_Curriculums_CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropIndex(
                name: "IX_AcademicSummaries_CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropIndex(
                name: "IX_Students_FirstEnrollmentTermId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "CurriculumId",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "FirstEnrollmentDate",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "FirstEnrollmentTermId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "RecordHistoryStatus",
                schema: "Generals",
                table: "RecordHistoryObservations");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "Generals",
                table: "RecordHistoryObservations",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
