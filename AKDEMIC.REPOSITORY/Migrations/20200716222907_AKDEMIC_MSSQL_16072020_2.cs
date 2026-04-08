using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_16072020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcademicDegree",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.AddColumn<string>(
                name: "AcademicDegreeBachelor",
                schema: "Enrollment",
                table: "Curriculums",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicDegreeProfessionalTitle",
                schema: "Enrollment",
                table: "Curriculums",
                maxLength: 255,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcademicDegreeBachelor",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.DropColumn(
                name: "AcademicDegreeProfessionalTitle",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.AddColumn<string>(
                name: "AcademicDegree",
                schema: "Enrollment",
                table: "Curriculums",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);
        }
    }
}
