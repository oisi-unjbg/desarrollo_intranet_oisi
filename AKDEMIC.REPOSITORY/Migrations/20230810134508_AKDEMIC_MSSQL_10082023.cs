using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_10082023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxStudyLevel",
                schema: "Generals",
                table: "Teachers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observation",
                schema: "Evaluation",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ObservationFile",
                schema: "Evaluation",
                table: "Projects",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FirstReportStartDate",
                schema: "Evaluation",
                table: "ProjectConfigurations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReportStartDate",
                schema: "Evaluation",
                table: "ProjectConfigurations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "SecondReportStartDate",
                schema: "Evaluation",
                table: "ProjectConfigurations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxStudyLevel",
                schema: "Generals",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "Observation",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "ObservationFile",
                schema: "Evaluation",
                table: "Projects");

            migrationBuilder.DropColumn(
                name: "FirstReportStartDate",
                schema: "Evaluation",
                table: "ProjectConfigurations");

            migrationBuilder.DropColumn(
                name: "LastReportStartDate",
                schema: "Evaluation",
                table: "ProjectConfigurations");

            migrationBuilder.DropColumn(
                name: "SecondReportStartDate",
                schema: "Evaluation",
                table: "ProjectConfigurations");
        }
    }
}
