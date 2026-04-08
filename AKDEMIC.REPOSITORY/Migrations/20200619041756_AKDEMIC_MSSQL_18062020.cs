using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_18062020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DecanalResolution",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "RectoralResolution",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "ApplyConcepts",
                schema: "Enrollment",
                table: "Terms");

            migrationBuilder.DropColumn(
                name: "Resolution",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "ResolutionFile",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "AprobeResolutionDate",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.DropColumn(
                name: "AprobeResolutionFile",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "TeachingManagement",
                table: "SyllabusTeachers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "TeachingManagement",
                table: "SyllabusTeachers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PresentationDate",
                schema: "TeachingManagement",
                table: "SyllabusTeachers",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "TeachingManagement",
                table: "SyllabusTeachers",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "TeachingManagement",
                table: "SyllabusTeachers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "TeachingManagement",
                table: "SyllabusTeachers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DecanalResolutionDate",
                schema: "Generals",
                table: "Careers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecanalResolutionNumber",
                schema: "Generals",
                table: "Careers",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Generals",
                table: "Careers",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "RectoralResolutionDate",
                schema: "Generals",
                table: "Careers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RectoralResolutionNumber",
                schema: "Generals",
                table: "Careers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DecanalResolutionDate",
                schema: "Generals",
                table: "AcademicPrograms",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecanalResolutionFile",
                schema: "Generals",
                table: "AcademicPrograms",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecanalResolutionNumber",
                schema: "Generals",
                table: "AcademicPrograms",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Generals",
                table: "AcademicPrograms",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "RectoralResolutionDate",
                schema: "Generals",
                table: "AcademicPrograms",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RectoralResolutionFile",
                schema: "Generals",
                table: "AcademicPrograms",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RectoralResolutionNumber",
                schema: "Generals",
                table: "AcademicPrograms",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ResolutionFile",
                schema: "Enrollment",
                table: "Terms",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ResolutionDate",
                schema: "Enrollment",
                table: "Terms",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<bool>(
                name: "ApplyAdditionalConcepts",
                schema: "Enrollment",
                table: "Terms",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DecanalResolutionDate",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecanalResolutionFile",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecanalResolutionNumber",
                schema: "Enrollment",
                table: "Faculties",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Enrollment",
                table: "Faculties",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "RectoralResolutionDate",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RectoralResolutionFile",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RectoralResolutionNumber",
                schema: "Enrollment",
                table: "Faculties",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AcademicDegree",
                schema: "Enrollment",
                table: "Curriculums",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedResolutionDate",
                schema: "Enrollment",
                table: "Curriculums",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApprovedResolutionFile",
                schema: "Enrollment",
                table: "Curriculums",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<string>(
                name: "PaternalSurname",
                schema: "Admission",
                table: "Postulants",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Admission",
                table: "Postulants",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "MaternalSurname",
                schema: "Admission",
                table: "Postulants",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "TeachingManagement",
                table: "SyllabusTeachers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "TeachingManagement",
                table: "SyllabusTeachers");

            migrationBuilder.DropColumn(
                name: "PresentationDate",
                schema: "TeachingManagement",
                table: "SyllabusTeachers");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "TeachingManagement",
                table: "SyllabusTeachers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "TeachingManagement",
                table: "SyllabusTeachers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "TeachingManagement",
                table: "SyllabusTeachers");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionDate",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionNumber",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionDate",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionNumber",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionDate",
                schema: "Generals",
                table: "AcademicPrograms");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionFile",
                schema: "Generals",
                table: "AcademicPrograms");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionNumber",
                schema: "Generals",
                table: "AcademicPrograms");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Generals",
                table: "AcademicPrograms");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionDate",
                schema: "Generals",
                table: "AcademicPrograms");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionFile",
                schema: "Generals",
                table: "AcademicPrograms");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionNumber",
                schema: "Generals",
                table: "AcademicPrograms");

            migrationBuilder.DropColumn(
                name: "ApplyAdditionalConcepts",
                schema: "Enrollment",
                table: "Terms");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionDate",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionFile",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionNumber",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionDate",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionFile",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionNumber",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "ApprovedResolutionDate",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.DropColumn(
                name: "ApprovedResolutionFile",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.AddColumn<string>(
                name: "DecanalResolution",
                schema: "Generals",
                table: "Careers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RectoralResolution",
                schema: "Generals",
                table: "Careers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ResolutionFile",
                schema: "Enrollment",
                table: "Terms",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "ResolutionDate",
                schema: "Enrollment",
                table: "Terms",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ApplyConcepts",
                schema: "Enrollment",
                table: "Terms",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Resolution",
                schema: "Enrollment",
                table: "Faculties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResolutionFile",
                schema: "Enrollment",
                table: "Faculties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AcademicDegree",
                schema: "Enrollment",
                table: "Curriculums",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AprobeResolutionDate",
                schema: "Enrollment",
                table: "Curriculums",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AprobeResolutionFile",
                schema: "Enrollment",
                table: "Curriculums",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "EntityId",
                schema: "EconomicManagement",
                table: "Payments",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PaternalSurname",
                schema: "Admission",
                table: "Postulants",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Admission",
                table: "Postulants",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "MaternalSurname",
                schema: "Admission",
                table: "Postulants",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 250,
                oldNullable: true);
        }
    }
}
