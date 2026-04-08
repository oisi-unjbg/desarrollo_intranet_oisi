using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_05062020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BankAgentCode",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankCashierCode",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankCondition",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BankAgentCode",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "BankCashierCode",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "BankCondition",
                schema: "EconomicManagement",
                table: "Payments");
        }
    }
}
