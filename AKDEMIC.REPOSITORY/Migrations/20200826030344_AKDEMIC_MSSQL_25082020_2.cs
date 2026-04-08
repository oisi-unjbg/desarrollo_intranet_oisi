using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_25082020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEvaluated",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareRecords");

            migrationBuilder.AddColumn<bool>(
                name: "IsEvaluated",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEvaluated",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents");

            migrationBuilder.AddColumn<bool>(
                name: "IsEvaluated",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareRecords",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
