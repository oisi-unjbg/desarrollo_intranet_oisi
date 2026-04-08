using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_25052023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Scholarships_Faculties_FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships");

            migrationBuilder.RenameColumn(
                name: "FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships",
                newName: "CareerId");

            migrationBuilder.RenameIndex(
                name: "IX_Scholarships_FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships",
                newName: "IX_Scholarships_CareerId");

            migrationBuilder.AddColumn<DateTime>(
                name: "PublicationDate",
                schema: "AcademicExchange",
                table: "AeGeneralFiles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "AcademicExchange",
                table: "AeGeneralFiles",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddForeignKey(
                name: "FK_Scholarships_Careers_CareerId",
                schema: "AcademicExchange",
                table: "Scholarships",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Scholarships_Careers_CareerId",
                schema: "AcademicExchange",
                table: "Scholarships");

            migrationBuilder.DropColumn(
                name: "PublicationDate",
                schema: "AcademicExchange",
                table: "AeGeneralFiles");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "AcademicExchange",
                table: "AeGeneralFiles");

            migrationBuilder.RenameColumn(
                name: "CareerId",
                schema: "AcademicExchange",
                table: "Scholarships",
                newName: "FacultyId");

            migrationBuilder.RenameIndex(
                name: "IX_Scholarships_CareerId",
                schema: "AcademicExchange",
                table: "Scholarships",
                newName: "IX_Scholarships_FacultyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Scholarships_Faculties_FacultyId",
                schema: "AcademicExchange",
                table: "Scholarships",
                column: "FacultyId",
                principalSchema: "Enrollment",
                principalTable: "Faculties",
                principalColumn: "Id");
        }
    }
}
