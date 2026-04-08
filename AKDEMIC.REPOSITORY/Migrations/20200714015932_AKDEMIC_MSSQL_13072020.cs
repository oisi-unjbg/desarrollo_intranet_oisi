using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_13072020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CurrentAccountId",
                schema: "EconomicManagement",
                table: "Incomes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                schema: "EconomicManagement",
                table: "Expenses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Concept",
                schema: "EconomicManagement",
                table: "BalanceTransfers",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "CutType",
                schema: "EconomicManagement",
                table: "BalanceTransfers",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                schema: "EconomicManagement",
                table: "BalanceTransfers",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsCutTransfer",
                schema: "EconomicManagement",
                table: "BalanceTransfers",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Order",
                schema: "EconomicManagement",
                table: "BalanceTransfers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceDocument",
                schema: "EconomicManagement",
                table: "BalanceTransfers",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserCurrentAccounts",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    CurrentAccountId = table.Column<Guid>(nullable: false),
                    IsExpenseAccount = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCurrentAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserCurrentAccounts_CurrentAccounts_CurrentAccountId",
                        column: x => x.CurrentAccountId,
                        principalSchema: "EconomicManagement",
                        principalTable: "CurrentAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserCurrentAccounts_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_CurrentAccountId",
                schema: "EconomicManagement",
                table: "Incomes",
                column: "CurrentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCurrentAccounts_CurrentAccountId",
                schema: "EconomicManagement",
                table: "UserCurrentAccounts",
                column: "CurrentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCurrentAccounts_UserId",
                schema: "EconomicManagement",
                table: "UserCurrentAccounts",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_CurrentAccounts_CurrentAccountId",
                schema: "EconomicManagement",
                table: "Incomes",
                column: "CurrentAccountId",
                principalSchema: "EconomicManagement",
                principalTable: "CurrentAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_CurrentAccounts_CurrentAccountId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropTable(
                name: "UserCurrentAccounts",
                schema: "EconomicManagement");

            migrationBuilder.DropIndex(
                name: "IX_Incomes_CurrentAccountId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropColumn(
                name: "CurrentAccountId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropColumn(
                name: "Comment",
                schema: "EconomicManagement",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "Concept",
                schema: "EconomicManagement",
                table: "BalanceTransfers");

            migrationBuilder.DropColumn(
                name: "CutType",
                schema: "EconomicManagement",
                table: "BalanceTransfers");

            migrationBuilder.DropColumn(
                name: "Date",
                schema: "EconomicManagement",
                table: "BalanceTransfers");

            migrationBuilder.DropColumn(
                name: "IsCutTransfer",
                schema: "EconomicManagement",
                table: "BalanceTransfers");

            migrationBuilder.DropColumn(
                name: "Order",
                schema: "EconomicManagement",
                table: "BalanceTransfers");

            migrationBuilder.DropColumn(
                name: "ReferenceDocument",
                schema: "EconomicManagement",
                table: "BalanceTransfers");
        }
    }
}
