using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_24022021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AcademicRecordCareers",
                schema: "Intranet");

            migrationBuilder.AddColumn<string>(
                name: "Instructions",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationTemplates",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Target",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationTemplates",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ApplicationTermAdmissionFiles",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false),
                    Url = table.Column<string>(nullable: true),
                    ApplicationTermId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationTermAdmissionFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationTermAdmissionFiles_ApplicationTerms_ApplicationTermId",
                        column: x => x.ApplicationTermId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AcademicRecordDepartments",
                schema: "Intranet",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    AcademicDepartmentId = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicRecordDepartments", x => new { x.UserId, x.AcademicDepartmentId });
                    table.ForeignKey(
                        name: "FK_AcademicRecordDepartments_AcademicDepartments_AcademicDepartmentId",
                        column: x => x.AcademicDepartmentId,
                        principalSchema: "Scale",
                        principalTable: "AcademicDepartments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AcademicRecordDepartments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermAdmissionFiles_ApplicationTermId",
                schema: "Admission",
                table: "ApplicationTermAdmissionFiles",
                column: "ApplicationTermId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicRecordDepartments_AcademicDepartmentId",
                schema: "Intranet",
                table: "AcademicRecordDepartments",
                column: "AcademicDepartmentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationTermAdmissionFiles",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "AcademicRecordDepartments",
                schema: "Intranet");

            migrationBuilder.DropColumn(
                name: "Instructions",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationTemplates");

            migrationBuilder.DropColumn(
                name: "Target",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationTemplates");

            migrationBuilder.CreateTable(
                name: "AcademicRecordCareers",
                schema: "Intranet",
                columns: table => new
                {
                    CareerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicRecordCareers", x => new { x.CareerId, x.UserId });
                    table.ForeignKey(
                        name: "FK_AcademicRecordCareers_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AcademicRecordCareers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicRecordCareers_UserId",
                schema: "Intranet",
                table: "AcademicRecordCareers",
                column: "UserId");
        }
    }
}
