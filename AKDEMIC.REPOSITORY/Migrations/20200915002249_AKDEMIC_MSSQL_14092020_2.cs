using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_14092020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Duration",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures");

            migrationBuilder.AddColumn<int>(
                name: "Duration",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Duration",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures");

            migrationBuilder.AddColumn<int>(
                name: "Duration",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
