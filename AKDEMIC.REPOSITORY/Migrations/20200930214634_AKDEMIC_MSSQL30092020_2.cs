using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL30092020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Dni",
                schema: "DocumentaryProcedure",
                table: "ExternalUsers");

            migrationBuilder.RenameTable(
                name: "ExternalUsers",
                schema: "DocumentaryProcedure",
                newName: "ExternalUsers",
                newSchema: "Generals");

            migrationBuilder.AddColumn<bool>(
                name: "IsAnonymous",
                schema: "Intranet",
                table: "Survey",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DocumentNumber",
                schema: "Generals",
                table: "ExternalUsers",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DocumentType",
                schema: "Generals",
                table: "ExternalUsers",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAnonymous",
                schema: "Intranet",
                table: "Survey");

            migrationBuilder.DropColumn(
                name: "DocumentNumber",
                schema: "Generals",
                table: "ExternalUsers");

            migrationBuilder.DropColumn(
                name: "DocumentType",
                schema: "Generals",
                table: "ExternalUsers");

            migrationBuilder.RenameTable(
                name: "ExternalUsers",
                schema: "Generals",
                newName: "ExternalUsers",
                newSchema: "DocumentaryProcedure");

            migrationBuilder.AddColumn<string>(
                name: "Dni",
                schema: "DocumentaryProcedure",
                table: "ExternalUsers",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");
        }
    }
}
