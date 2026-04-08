using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_14092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DeanFaculties_AspNetUsers_UserId",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropIndex(
                name: "IX_DeanFaculties_UserId",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "Grade",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeanId",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecretaryId",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeanGrade",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeanId",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecretaryId",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeanFaculties_DeanId",
                schema: "Intranet",
                table: "DeanFaculties",
                column: "DeanId");

            migrationBuilder.CreateIndex(
                name: "IX_DeanFaculties_SecretaryId",
                schema: "Intranet",
                table: "DeanFaculties",
                column: "SecretaryId");

            migrationBuilder.CreateIndex(
                name: "IX_Faculties_DeanId",
                schema: "Enrollment",
                table: "Faculties",
                column: "DeanId");

            migrationBuilder.CreateIndex(
                name: "IX_Faculties_SecretaryId",
                schema: "Enrollment",
                table: "Faculties",
                column: "SecretaryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Faculties_AspNetUsers_DeanId",
                schema: "Enrollment",
                table: "Faculties",
                column: "DeanId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Faculties_AspNetUsers_SecretaryId",
                schema: "Enrollment",
                table: "Faculties",
                column: "SecretaryId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DeanFaculties_AspNetUsers_DeanId",
                schema: "Intranet",
                table: "DeanFaculties",
                column: "DeanId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DeanFaculties_AspNetUsers_SecretaryId",
                schema: "Intranet",
                table: "DeanFaculties",
                column: "SecretaryId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Faculties_AspNetUsers_DeanId",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropForeignKey(
                name: "FK_Faculties_AspNetUsers_SecretaryId",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropForeignKey(
                name: "FK_DeanFaculties_AspNetUsers_DeanId",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropForeignKey(
                name: "FK_DeanFaculties_AspNetUsers_SecretaryId",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropIndex(
                name: "IX_DeanFaculties_DeanId",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropIndex(
                name: "IX_DeanFaculties_SecretaryId",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropIndex(
                name: "IX_Faculties_DeanId",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropIndex(
                name: "IX_Faculties_SecretaryId",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "DeanId",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "SecretaryId",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "DeanGrade",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "DeanId",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "SecretaryId",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.AddColumn<string>(
                name: "Grade",
                schema: "Intranet",
                table: "DeanFaculties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Intranet",
                table: "DeanFaculties",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeanFaculties_UserId",
                schema: "Intranet",
                table: "DeanFaculties",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_DeanFaculties_AspNetUsers_UserId",
                schema: "Intranet",
                table: "DeanFaculties",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
