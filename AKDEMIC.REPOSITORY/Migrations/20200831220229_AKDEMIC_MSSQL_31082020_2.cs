using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_31082020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ObservationStatus",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ObservationStatus",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "Admission",
                table: "EntityLoadFormats");
        }
    }
}
