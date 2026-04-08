using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_19082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ConceptId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasPicture",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Procedures_ConceptId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                column: "ConceptId");

            migrationBuilder.AddForeignKey(
                name: "FK_Procedures_Concepts_ConceptId",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                column: "ConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Procedures_Concepts_ConceptId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropIndex(
                name: "IX_Procedures_ConceptId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "ConceptId",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "HasPicture",
                schema: "DocumentaryProcedure",
                table: "Procedures");
        }
    }
}
