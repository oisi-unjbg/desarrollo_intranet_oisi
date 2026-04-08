using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_27102020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Show",
                schema: "Laurassia",
                table: "VirtualClasses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Show",
                schema: "Laurassia",
                table: "VForums",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Show",
                schema: "Laurassia",
                table: "VExams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Show",
                schema: "Laurassia",
                table: "Resources",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Show",
                schema: "Laurassia",
                table: "Readings",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Show",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Show",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropColumn(
                name: "Show",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "Show",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "Show",
                schema: "Laurassia",
                table: "Resources");

            migrationBuilder.DropColumn(
                name: "Show",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropColumn(
                name: "Show",
                schema: "Laurassia",
                table: "Homeworks");
        }
    }
}
