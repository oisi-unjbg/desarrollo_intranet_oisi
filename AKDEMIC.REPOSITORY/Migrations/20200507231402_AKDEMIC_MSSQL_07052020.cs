using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_07052020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndTime",
                schema: "Scale",
                table: "WorkerTrainings");

            migrationBuilder.DropColumn(
                name: "StartTime",
                schema: "Scale",
                table: "WorkerTrainings");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                schema: "Scale",
                table: "WorkerTrainings",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                schema: "Scale",
                table: "WorkerTrainings",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "Intranet",
                table: "AcademicHistories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "Intranet",
                table: "AcademicHistories",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                schema: "Scale",
                table: "WorkerTrainings");

            migrationBuilder.DropColumn(
                name: "StartDate",
                schema: "Scale",
                table: "WorkerTrainings");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "Intranet",
                table: "AcademicHistories");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "Intranet",
                table: "AcademicHistories");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndTime",
                schema: "Scale",
                table: "WorkerTrainings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "StartTime",
                schema: "Scale",
                table: "WorkerTrainings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
