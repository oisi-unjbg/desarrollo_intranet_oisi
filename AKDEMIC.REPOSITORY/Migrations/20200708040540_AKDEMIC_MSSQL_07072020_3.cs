using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_07072020_3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Percentage",
                schema: "Laurassia",
                table: "Alternatives",
                type: "decimal(8, 5)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations",
                nullable: false,
                defaultValue: (byte)1);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations");

            migrationBuilder.AlterColumn<decimal>(
                name: "Percentage",
                schema: "Laurassia",
                table: "Alternatives",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(8, 5)");
        }
    }
}
