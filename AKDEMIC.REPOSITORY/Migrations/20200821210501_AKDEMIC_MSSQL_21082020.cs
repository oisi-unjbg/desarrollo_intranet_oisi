using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_21082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UniversityPreparationId",
                schema: "Admission",
                table: "Postulants",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UniversityPreparationId",
                schema: "Admission",
                table: "Postulants");
        }
    }
}
