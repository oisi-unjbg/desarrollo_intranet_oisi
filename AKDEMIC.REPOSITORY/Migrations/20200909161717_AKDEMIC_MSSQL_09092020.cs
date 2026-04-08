using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_09092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Intranet",
                table: "MedicalAppointments",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "RequiredCredits",
                schema: "Enrollment",
                table: "AcademicYearCourses",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "HistoricalReferredAppointments",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    DateReferred = table.Column<DateTime>(nullable: false),
                    MedicalAppointmentId = table.Column<Guid>(nullable: false),
                    DoctorId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoricalReferredAppointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoricalReferredAppointments_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalSchema: "Generals",
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistoricalReferredAppointments_MedicalAppointments_MedicalAppointmentId",
                        column: x => x.MedicalAppointmentId,
                        principalSchema: "Intranet",
                        principalTable: "MedicalAppointments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HistoricalReferredAppointments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalAppointments_UserId",
                schema: "Intranet",
                table: "MedicalAppointments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalReferredAppointments_DoctorId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalReferredAppointments_MedicalAppointmentId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "MedicalAppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoricalReferredAppointments_UserId",
                schema: "Intranet",
                table: "HistoricalReferredAppointments",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalAppointments_AspNetUsers_UserId",
                schema: "Intranet",
                table: "MedicalAppointments",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalAppointments_AspNetUsers_UserId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropTable(
                name: "HistoricalReferredAppointments",
                schema: "Intranet");

            migrationBuilder.DropIndex(
                name: "IX_MedicalAppointments_UserId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Intranet",
                table: "MedicalAppointments");

            migrationBuilder.AlterColumn<int>(
                name: "RequiredCredits",
                schema: "Enrollment",
                table: "AcademicYearCourses",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal));
        }
    }
}
