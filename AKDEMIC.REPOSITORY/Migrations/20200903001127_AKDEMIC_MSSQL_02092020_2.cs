using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_02092020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Intranet",
                table: "StudentInformations",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentInformations_TermId",
                schema: "Intranet",
                table: "StudentInformations",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentInformations_Terms_TermId",
                schema: "Intranet",
                table: "StudentInformations",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentInformations_Terms_TermId",
                schema: "Intranet",
                table: "StudentInformations");

            migrationBuilder.DropIndex(
                name: "IX_StudentInformations_TermId",
                schema: "Intranet",
                table: "StudentInformations");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Intranet",
                table: "StudentInformations");
        }
    }
}
