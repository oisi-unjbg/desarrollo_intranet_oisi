using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_16072020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NutritionalRecords_MedicalAppointments_MedicalAppointmentId",
                schema: "Intranet",
                table: "NutritionalRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicConsults_MedicalAppointments_MedicalAppointmentId",
                schema: "Intranet",
                table: "TopicConsults");

            migrationBuilder.DropIndex(
                name: "IX_TopicConsults_MedicalAppointmentId",
                schema: "Intranet",
                table: "TopicConsults");

            migrationBuilder.DropIndex(
                name: "IX_NutritionalRecords_MedicalAppointmentId",
                schema: "Intranet",
                table: "NutritionalRecords");

            migrationBuilder.DropColumn(
                name: "MedicalAppointmentId",
                schema: "Intranet",
                table: "TopicConsults");

            migrationBuilder.DropColumn(
                name: "MedicalAppointmentId",
                schema: "Intranet",
                table: "NutritionalRecords");

            migrationBuilder.AddColumn<decimal>(
                name: "CumulativeScore",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TermScore",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "AdmissionDate",
                schema: "Generals",
                table: "Students",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAppointments_NutritionalRecords_NutritionalRecordId",
                schema: "Intranet",
                table: "NutritionalRecords",
                column: "Id",
                principalSchema: "Intranet",
                principalTable: "MedicalAppointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAppointments_TopicConsults_TopicConsultId",
                schema: "Intranet",
                table: "TopicConsults",
                column: "Id",
                principalSchema: "Intranet",
                principalTable: "MedicalAppointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAppointments_NutritionalRecords_NutritionalRecordId",
                schema: "Intranet",
                table: "NutritionalRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAppointments_TopicConsults_TopicConsultId",
                schema: "Intranet",
                table: "TopicConsults");

            migrationBuilder.DropColumn(
                name: "CumulativeScore",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "TermScore",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "AdmissionDate",
                schema: "Generals",
                table: "Students");

            migrationBuilder.AddColumn<Guid>(
                name: "MedicalAppointmentId",
                schema: "Intranet",
                table: "TopicConsults",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "MedicalAppointmentId",
                schema: "Intranet",
                table: "NutritionalRecords",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TopicConsults_MedicalAppointmentId",
                schema: "Intranet",
                table: "TopicConsults",
                column: "MedicalAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_NutritionalRecords_MedicalAppointmentId",
                schema: "Intranet",
                table: "NutritionalRecords",
                column: "MedicalAppointmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_NutritionalRecords_MedicalAppointments_MedicalAppointmentId",
                schema: "Intranet",
                table: "NutritionalRecords",
                column: "MedicalAppointmentId",
                principalSchema: "Intranet",
                principalTable: "MedicalAppointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicConsults_MedicalAppointments_MedicalAppointmentId",
                schema: "Intranet",
                table: "TopicConsults",
                column: "MedicalAppointmentId",
                principalSchema: "Intranet",
                principalTable: "MedicalAppointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
