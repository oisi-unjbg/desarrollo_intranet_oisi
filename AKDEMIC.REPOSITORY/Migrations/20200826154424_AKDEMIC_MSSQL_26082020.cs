using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_26082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "WasBankPaymentUsed",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WasBankPaymentUsed",
                schema: "EconomicManagement",
                table: "Payments");
        }
    }
}
