using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_09062020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "TeachingManagement",
                table: "SyllabusRequests",
                nullable: false,
                defaultValue: (byte)3);

            migrationBuilder.AddColumn<Guid>(
                name: "ClientId",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_ClientId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "ClientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Clients_ClientId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "ClientId",
                principalSchema: "EconomicManagement",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Clients_ClientId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_ClientId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "TeachingManagement",
                table: "SyllabusRequests");

            migrationBuilder.DropColumn(
                name: "ClientId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "DocumentaryProcedure",
                table: "Dependencies");
        }
    }
}
