using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_17082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherTermInforms_AspNetUsers_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms");

            migrationBuilder.DropForeignKey(
                name: "FK_TermInforms_AspNetUsers_UserId",
                schema: "TeachingManagement",
                table: "TermInforms");

            migrationBuilder.DropIndex(
                name: "IX_TermInforms_UserId",
                schema: "TeachingManagement",
                table: "TermInforms");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "TeachingManagement",
                table: "TermInforms");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "TeachingManagement",
                table: "TermInforms");

            migrationBuilder.DropColumn(
                name: "Url",
                schema: "TeachingManagement",
                table: "TermInforms");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "TeachingManagement",
                table: "TermInforms");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "TeachingManagement",
                table: "TeacherTermInforms");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "TeachingManagement",
                table: "TeacherTermInforms");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "TeachingManagement",
                table: "TeacherTermInforms");

            migrationBuilder.AlterColumn<byte>(
                name: "Type",
                schema: "TeachingManagement",
                table: "TermInforms",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "TeachingManagement",
                table: "TermInforms",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<byte>(
                name: "RequestType",
                schema: "TeachingManagement",
                table: "TermInforms",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<Guid>(
                name: "SectionId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicDepartmentDirectorId",
                schema: "Scale",
                table: "AcademicDepartments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicDepartmentSecretaryId",
                schema: "Scale",
                table: "AcademicDepartments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observation",
                schema: "Intranet",
                table: "StudentAbsenceJustifications",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeacherId",
                schema: "Intranet",
                table: "StudentAbsenceJustifications",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FileURL",
                schema: "Generals",
                table: "RecordHistories",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuantityPrinted",
                schema: "Generals",
                table: "RecordHistories",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherTermInforms_SectionId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicDepartments_AcademicDepartmentDirectorId",
                schema: "Scale",
                table: "AcademicDepartments",
                column: "AcademicDepartmentDirectorId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicDepartments_AcademicDepartmentSecretaryId",
                schema: "Scale",
                table: "AcademicDepartments",
                column: "AcademicDepartmentSecretaryId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAbsenceJustifications_TeacherId",
                schema: "Intranet",
                table: "StudentAbsenceJustifications",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentAbsenceJustifications_Teachers_TeacherId",
                schema: "Intranet",
                table: "StudentAbsenceJustifications",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicDepartments_AspNetUsers_AcademicDepartmentDirectorId",
                schema: "Scale",
                table: "AcademicDepartments",
                column: "AcademicDepartmentDirectorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicDepartments_AspNetUsers_AcademicDepartmentSecretaryId",
                schema: "Scale",
                table: "AcademicDepartments",
                column: "AcademicDepartmentSecretaryId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherTermInforms_Sections_SectionId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms",
                column: "SectionId",
                principalSchema: "Enrollment",
                principalTable: "Sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherTermInforms_Teachers_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentAbsenceJustifications_Teachers_TeacherId",
                schema: "Intranet",
                table: "StudentAbsenceJustifications");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicDepartments_AspNetUsers_AcademicDepartmentDirectorId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicDepartments_AspNetUsers_AcademicDepartmentSecretaryId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherTermInforms_Sections_SectionId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms");

            migrationBuilder.DropForeignKey(
                name: "FK_TeacherTermInforms_Teachers_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms");

            migrationBuilder.DropIndex(
                name: "IX_TeacherTermInforms_SectionId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms");

            migrationBuilder.DropIndex(
                name: "IX_AcademicDepartments_AcademicDepartmentDirectorId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropIndex(
                name: "IX_AcademicDepartments_AcademicDepartmentSecretaryId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropIndex(
                name: "IX_StudentAbsenceJustifications_TeacherId",
                schema: "Intranet",
                table: "StudentAbsenceJustifications");

            migrationBuilder.DropColumn(
                name: "RequestType",
                schema: "TeachingManagement",
                table: "TermInforms");

            migrationBuilder.DropColumn(
                name: "SectionId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms");

            migrationBuilder.DropColumn(
                name: "AcademicDepartmentDirectorId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropColumn(
                name: "AcademicDepartmentSecretaryId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropColumn(
                name: "Observation",
                schema: "Intranet",
                table: "StudentAbsenceJustifications");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                schema: "Intranet",
                table: "StudentAbsenceJustifications");

            migrationBuilder.DropColumn(
                name: "FileURL",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "QuantityPrinted",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                schema: "TeachingManagement",
                table: "TermInforms",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte));

            migrationBuilder.AlterColumn<Guid>(
                name: "SectionId",
                schema: "TeachingManagement",
                table: "TermInforms",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "TeachingManagement",
                table: "TermInforms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "TeachingManagement",
                table: "TermInforms",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Url",
                schema: "TeachingManagement",
                table: "TermInforms",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "TeachingManagement",
                table: "TermInforms",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "TeachingManagement",
                table: "TeacherTermInforms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "TeachingManagement",
                table: "TeacherTermInforms",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "State",
                schema: "TeachingManagement",
                table: "TeacherTermInforms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TermInforms_UserId",
                schema: "TeachingManagement",
                table: "TermInforms",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherTermInforms_AspNetUsers_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherTermInforms",
                column: "TeacherId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TermInforms_AspNetUsers_UserId",
                schema: "TeachingManagement",
                table: "TermInforms",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
