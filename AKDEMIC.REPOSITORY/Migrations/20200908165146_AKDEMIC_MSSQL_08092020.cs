using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_08092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WeeklyAttendanceReports",
                schema: "Intranet",
                columns: table => new
                {
                    SectionId = table.Column<Guid>(nullable: false),
                    Week = table.Column<int>(nullable: false),
                    Attendances = table.Column<int>(nullable: false),
                    Absences = table.Column<int>(nullable: false),
                    AverageAttendances = table.Column<decimal>(nullable: false),
                    AverageAbsences = table.Column<decimal>(nullable: false),
                    AttendancePercentage = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklyAttendanceReports", x => new { x.SectionId, x.Week });
                    table.ForeignKey(
                        name: "FK_WeeklyAttendanceReports_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WeeklyAttendanceReports",
                schema: "Intranet");
        }
    }
}
