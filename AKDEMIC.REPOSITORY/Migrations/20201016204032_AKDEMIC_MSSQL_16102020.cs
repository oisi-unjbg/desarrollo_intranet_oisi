using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_16102020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_Specialties_SpecialtyId",
                schema: "Generals",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_SpecialtyId",
                schema: "Generals",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "SpecialtyId",
                schema: "Generals",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Intranet",
                table: "Specialties");

            migrationBuilder.RenameTable(
                name: "Specialties",
                schema: "Intranet",
                newName: "Specialties",
                newSchema: "Generals");

            migrationBuilder.AddColumn<Guid>(
                name: "SpecialtyId",
                schema: "Generals",
                table: "Students",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DoctorSpecialtyId",
                schema: "Generals",
                table: "Doctors",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "WasApplied",
                schema: "Enrollment",
                table: "AdminEnrollments",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DependencyFromId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicProgramId",
                schema: "Generals",
                table: "Specialties",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "Generals",
                table: "Specialties",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DecanalResolutionDate",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecanalResolutionFile",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DecanalResolutionNumber",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Generals",
                table: "Specialties",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RectoralResolutionDate",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RectoralResolutionFile",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RectoralResolutionNumber",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Generals",
                table: "Specialties",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DoctorSpecialties",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorSpecialties", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_SpecialtyId",
                schema: "Generals",
                table: "Students",
                column: "SpecialtyId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_DoctorSpecialtyId",
                schema: "Generals",
                table: "Doctors",
                column: "DoctorSpecialtyId");

            migrationBuilder.CreateIndex(
                name: "IX_CardPaymentHeaders_UserId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProcedureDerivations_DependencyFromId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                column: "DependencyFromId");

            migrationBuilder.CreateIndex(
                name: "IX_Specialties_AcademicProgramId",
                schema: "Generals",
                table: "Specialties",
                column: "AcademicProgramId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProcedureDerivations_Dependencies_DependencyFromId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                column: "DependencyFromId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "Dependencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CardPaymentHeaders_AspNetUsers_UserId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_DoctorSpecialties_DoctorSpecialtyId",
                schema: "Generals",
                table: "Doctors",
                column: "DoctorSpecialtyId",
                principalSchema: "Intranet",
                principalTable: "DoctorSpecialties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Specialties_AcademicPrograms_AcademicProgramId",
                schema: "Generals",
                table: "Specialties",
                column: "AcademicProgramId",
                principalSchema: "Generals",
                principalTable: "AcademicPrograms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Specialties_SpecialtyId",
                schema: "Generals",
                table: "Students",
                column: "SpecialtyId",
                principalSchema: "Generals",
                principalTable: "Specialties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProcedureDerivations_Dependencies_DependencyFromId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropForeignKey(
                name: "FK_CardPaymentHeaders_AspNetUsers_UserId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_DoctorSpecialties_DoctorSpecialtyId",
                schema: "Generals",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_Specialties_AcademicPrograms_AcademicProgramId",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_Specialties_SpecialtyId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropTable(
                name: "DoctorSpecialties",
                schema: "Intranet");

            migrationBuilder.DropIndex(
                name: "IX_Students_SpecialtyId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_DoctorSpecialtyId",
                schema: "Generals",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_CardPaymentHeaders_UserId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropIndex(
                name: "IX_UserProcedureDerivations_DependencyFromId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropIndex(
                name: "IX_Specialties_AcademicProgramId",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "SpecialtyId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "DoctorSpecialtyId",
                schema: "Generals",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "WasApplied",
                schema: "Enrollment",
                table: "AdminEnrollments");

            migrationBuilder.DropColumn(
                name: "DependencyFromId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropColumn(
                name: "AcademicProgramId",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionDate",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionFile",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "DecanalResolutionNumber",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionDate",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionFile",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "RectoralResolutionNumber",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Generals",
                table: "Specialties");

            migrationBuilder.RenameTable(
                name: "Specialties",
                schema: "Generals",
                newName: "Specialties",
                newSchema: "Intranet");

            migrationBuilder.AddColumn<Guid>(
                name: "SpecialtyId",
                schema: "Generals",
                table: "Doctors",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Intranet",
                table: "Specialties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_SpecialtyId",
                schema: "Generals",
                table: "Doctors",
                column: "SpecialtyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_Specialties_SpecialtyId",
                schema: "Generals",
                table: "Doctors",
                column: "SpecialtyId",
                principalSchema: "Intranet",
                principalTable: "Specialties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
