using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_10072020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateReffered",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observation",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Reffered",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAppointments_PsychologicalRecords_PsychologicalRecordId",
                schema: "Intranet",
                table: "PsychologicalRecords",
                column: "Id",
                principalSchema: "Intranet",
                principalTable: "MedicalAppointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAppointments_PsychologicalRecords_PsychologicalRecordId",
                schema: "Intranet",
                table: "PsychologicalRecords");

            migrationBuilder.DropColumn(
                name: "DateReffered",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "Observation",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "Reffered",
                schema: "Intranet",
                table: "MedicalAppointments");
        }
    }
}
