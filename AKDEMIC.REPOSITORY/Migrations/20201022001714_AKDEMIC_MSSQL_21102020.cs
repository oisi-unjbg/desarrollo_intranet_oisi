using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_21102020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubstituteExams_SubstituteExamDetails_SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropIndex(
                name: "IX_SubstituteExams_SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropColumn(
                name: "SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.AddColumn<Guid>(
                name: "SectionId",
                schema: "Intranet",
                table: "SubstituteExams",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SubstituteExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SearchId",
                schema: "Generals",
                table: "Specialties",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SpecialtyId",
                schema: "Enrollment",
                table: "Courses",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrderMeritBySchool",
                schema: "Admission",
                table: "Postulants",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SubstituteExams_SectionId",
                schema: "Intranet",
                table: "SubstituteExams",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SubstituteExams_SubstituteExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams",
                column: "SubstituteExamDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_Courses_SpecialtyId",
                schema: "Enrollment",
                table: "Courses",
                column: "SpecialtyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Specialties_SpecialtyId",
                schema: "Enrollment",
                table: "Courses",
                column: "SpecialtyId",
                principalSchema: "Generals",
                principalTable: "Specialties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SubstituteExams_Sections_SectionId",
                schema: "Intranet",
                table: "SubstituteExams",
                column: "SectionId",
                principalSchema: "Enrollment",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SubstituteExams_SubstituteExamDetails_SubstituteExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams",
                column: "SubstituteExamDetailId",
                principalSchema: "Intranet",
                principalTable: "SubstituteExamDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Specialties_SpecialtyId",
                schema: "Enrollment",
                table: "Courses");

            migrationBuilder.DropForeignKey(
                name: "FK_SubstituteExams_Sections_SectionId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropForeignKey(
                name: "FK_SubstituteExams_SubstituteExamDetails_SubstituteExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropIndex(
                name: "IX_SubstituteExams_SectionId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropIndex(
                name: "IX_SubstituteExams_SubstituteExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropIndex(
                name: "IX_Courses_SpecialtyId",
                schema: "Enrollment",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "SectionId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropColumn(
                name: "SubstituteExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropColumn(
                name: "SearchId",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "SpecialtyId",
                schema: "Enrollment",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "OrderMeritBySchool",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.AddColumn<Guid>(
                name: "SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SubstituteExams_SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams",
                column: "SubstitueExamDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_SubstituteExams_SubstituteExamDetails_SubstitueExamDetailId",
                schema: "Intranet",
                table: "SubstituteExams",
                column: "SubstitueExamDetailId",
                principalSchema: "Intranet",
                principalTable: "SubstituteExamDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
