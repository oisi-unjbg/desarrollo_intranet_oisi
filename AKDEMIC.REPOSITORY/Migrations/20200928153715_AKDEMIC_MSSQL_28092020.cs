using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_28092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EndAcademicYear",
                schema: "Generals",
                table: "RecordHistories",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EndTerm",
                schema: "Generals",
                table: "RecordHistories",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "StartAcademicYear",
                schema: "Generals",
                table: "RecordHistories",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StartTerm",
                schema: "Generals",
                table: "RecordHistories",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndAcademicYear",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "EndTerm",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "StartAcademicYear",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "StartTerm",
                schema: "Generals",
                table: "RecordHistories");
        }
    }
}
