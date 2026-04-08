using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_09052020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeacherId",
                schema: "Intranet",
                table: "Classes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NonTeachingLoads_TermId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_Classes_TeacherId",
                schema: "Intranet",
                table: "Classes",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Classes_Teachers_TeacherId",
                schema: "Intranet",
                table: "Classes",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NonTeachingLoads_Terms_TermId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classes_Teachers_TeacherId",
                schema: "Intranet",
                table: "Classes");

            migrationBuilder.DropForeignKey(
                name: "FK_NonTeachingLoads_Terms_TermId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads");

            migrationBuilder.DropIndex(
                name: "IX_NonTeachingLoads_TermId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads");

            migrationBuilder.DropIndex(
                name: "IX_Classes_TeacherId",
                schema: "Intranet",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                schema: "Intranet",
                table: "Classes");
        }
    }
}
