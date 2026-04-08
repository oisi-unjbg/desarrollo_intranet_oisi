using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_05092022 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "QualificationDateTime",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JsonAcademicYears",
                schema: "Generals",
                table: "RecordHistories",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FacultyId",
                schema: "Enrollment",
                table: "Classrooms",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalUserId",
                schema: "EconomicManagement",
                table: "PaymentToValidates",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "FinalScore",
                schema: "Admission",
                table: "Postulants",
                type: "decimal(18,3)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.CreateTable(
                name: "AeGeneralFiles",
                schema: "AcademicExchange",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Path = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AeGeneralFiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CareerLicensures",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    ResolutionFile = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    CareerId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareerLicensures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CareerLicensures_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentPortfolios",
                schema: "Intranet",
                columns: table => new
                {
                    StudentId = table.Column<Guid>(nullable: false),
                    Type = table.Column<byte>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    File = table.Column<string>(nullable: true),
                    ReceptionDate = table.Column<DateTime>(nullable: true),
                    ValidationDate = table.Column<DateTime>(nullable: true),
                    IsValidated = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentPortfolios", x => new { x.StudentId, x.Type });
                    table.ForeignKey(
                        name: "FK_StudentPortfolios_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSummaries_CampusId",
                schema: "Intranet",
                table: "AcademicSummaries",
                column: "CampusId");

            migrationBuilder.CreateIndex(
                name: "IX_Classrooms_FacultyId",
                schema: "Enrollment",
                table: "Classrooms",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentToValidates_ExternalUserId",
                schema: "EconomicManagement",
                table: "PaymentToValidates",
                column: "ExternalUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CareerLicensures_CareerId",
                schema: "Generals",
                table: "CareerLicensures",
                column: "CareerId");

            migrationBuilder.AddForeignKey(
                name: "FK_PaymentToValidates_ExternalUsers_ExternalUserId",
                schema: "EconomicManagement",
                table: "PaymentToValidates",
                column: "ExternalUserId",
                principalSchema: "Generals",
                principalTable: "ExternalUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Classrooms_Faculties_FacultyId",
                schema: "Enrollment",
                table: "Classrooms",
                column: "FacultyId",
                principalSchema: "Enrollment",
                principalTable: "Faculties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicSummaries_Campuses_CampusId",
                schema: "Intranet",
                table: "AcademicSummaries",
                column: "CampusId",
                principalSchema: "Enrollment",
                principalTable: "Campuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PaymentToValidates_ExternalUsers_ExternalUserId",
                schema: "EconomicManagement",
                table: "PaymentToValidates");

            migrationBuilder.DropForeignKey(
                name: "FK_Classrooms_Faculties_FacultyId",
                schema: "Enrollment",
                table: "Classrooms");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSummaries_Campuses_CampusId",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropTable(
                name: "AeGeneralFiles",
                schema: "AcademicExchange");

            migrationBuilder.DropTable(
                name: "CareerLicensures",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "StudentPortfolios",
                schema: "Intranet");

            migrationBuilder.DropIndex(
                name: "IX_AcademicSummaries_CampusId",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropIndex(
                name: "IX_Classrooms_FacultyId",
                schema: "Enrollment",
                table: "Classrooms");

            migrationBuilder.DropIndex(
                name: "IX_PaymentToValidates_ExternalUserId",
                schema: "EconomicManagement",
                table: "PaymentToValidates");

            migrationBuilder.DropColumn(
                name: "QualificationDateTime",
                schema: "PreprofesionalPractice",
                table: "InternshipRequests");

            migrationBuilder.DropColumn(
                name: "JsonAcademicYears",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "FacultyId",
                schema: "Enrollment",
                table: "Classrooms");

            migrationBuilder.DropColumn(
                name: "ExternalUserId",
                schema: "EconomicManagement",
                table: "PaymentToValidates");

            migrationBuilder.AlterColumn<decimal>(
                name: "FinalScore",
                schema: "Admission",
                table: "Postulants",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,3)");
        }
    }
}
