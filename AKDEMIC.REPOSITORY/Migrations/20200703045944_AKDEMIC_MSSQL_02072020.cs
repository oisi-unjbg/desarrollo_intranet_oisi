using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_02072020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluationStudents_ExtraordinaryEvaluationStudentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_Courses_CourseId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_Teachers_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_Terms_TermId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropTable(
                name: "ScaleReportSectionRecords",
                schema: "Scale");

            migrationBuilder.DropTable(
                name: "ScaleReportRecords",
                schema: "Scale");

            migrationBuilder.DropIndex(
                name: "IX_ExtraordinaryEvaluationStudents_CourseId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropIndex(
                name: "IX_ExtraordinaryEvaluationStudents_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropIndex(
                name: "IX_ExtraordinaryEvaluationStudents_TermId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropIndex(
                name: "IX_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluationStudentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropColumn(
                name: "Amount",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropColumn(
                name: "CourseId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "File",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "Resolution",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "ExtraordinaryEvaluationStudentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.AddColumn<byte>(
                name: "PdfTemplate",
                schema: "Intranet",
                table: "Invoices",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Intranet",
                table: "Invoices",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "Intranet",
                table: "InvoiceDetails",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "IgvAmount",
                schema: "Intranet",
                table: "InvoiceDetails",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Quantity",
                schema: "Intranet",
                table: "InvoiceDetails",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SubTotal",
                schema: "Intranet",
                table: "InvoiceDetails",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Total",
                schema: "Intranet",
                table: "InvoiceDetails",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicHistoryId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Intranet",
                table: "EvaluationReports",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequiredCredits",
                schema: "Enrollment",
                table: "Curriculums",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "OtherQualifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    SectionId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    CourseUnitId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OtherQualifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OtherQualifications_CourseUnits_CourseUnitId",
                        column: x => x.CourseUnitId,
                        principalSchema: "Enrollment",
                        principalTable: "CourseUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OtherQualifications_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExtraordinaryEvaluations",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TermId = table.Column<Guid>(nullable: false),
                    CourseId = table.Column<Guid>(nullable: false),
                    Resolution = table.Column<string>(nullable: true),
                    ResolutionFile = table.Column<string>(nullable: true),
                    TeacherId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraordinaryEvaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtraordinaryEvaluations_Courses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "Enrollment",
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtraordinaryEvaluations_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtraordinaryEvaluations_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScaleReportHistories",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Code = table.Column<string>(nullable: true),
                    Charge = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Destiny = table.Column<string>(nullable: true),
                    Url = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScaleReportHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScaleReportHistories_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScaleReportProfiles",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScaleReportProfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OtherQualificationStudents",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    StudentSectionId = table.Column<Guid>(nullable: false),
                    Score = table.Column<decimal>(nullable: false),
                    OtherQualificationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OtherQualificationStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OtherQualificationStudents_OtherQualifications_OtherQualificationId",
                        column: x => x.OtherQualificationId,
                        principalTable: "OtherQualifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScaleReportProfileDetails",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ScalePdfSectionNumber = table.Column<int>(nullable: false),
                    ScaleReportProfileId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScaleReportProfileDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScaleReportProfileDetails_ScaleReportProfiles_ScaleReportProfileId",
                        column: x => x.ScaleReportProfileId,
                        principalSchema: "Scale",
                        principalTable: "ScaleReportProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_UserId",
                schema: "Intranet",
                table: "Invoices",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_AcademicHistoryId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "AcademicHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "ExtraordinaryEvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                column: "ExtraordinaryEvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationCommittees_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluationReports_TermId",
                schema: "Intranet",
                table: "EvaluationReports",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes",
                column: "RelatedInvoiceId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherQualifications_CourseUnitId",
                table: "OtherQualifications",
                column: "CourseUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherQualifications_SectionId",
                table: "OtherQualifications",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherQualificationStudents_OtherQualificationId",
                table: "OtherQualificationStudents",
                column: "OtherQualificationId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluations_CourseId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluations_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluations_TermId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluations",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_ScaleReportHistories_UserId",
                schema: "Scale",
                table: "ScaleReportHistories",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ScaleReportProfileDetails_ScaleReportProfileId",
                schema: "Scale",
                table: "ScaleReportProfileDetails",
                column: "ScaleReportProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_Invoices_RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes",
                column: "RelatedInvoiceId",
                principalSchema: "Intranet",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EvaluationReports_Terms_TermId",
                schema: "Intranet",
                table: "EvaluationReports",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluations_ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                column: "ExtraordinaryEvaluationId",
                principalSchema: "Intranet",
                principalTable: "ExtraordinaryEvaluations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraordinaryEvaluationCommittees_Teachers_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_AcademicHistories_AcademicHistoryId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "AcademicHistoryId",
                principalSchema: "Intranet",
                principalTable: "AcademicHistories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_ExtraordinaryEvaluations_ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "ExtraordinaryEvaluationId",
                principalSchema: "Intranet",
                principalTable: "ExtraordinaryEvaluations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_AspNetUsers_UserId",
                schema: "Intranet",
                table: "Invoices",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_Invoices_RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropForeignKey(
                name: "FK_EvaluationReports_Terms_TermId",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluations_ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtraordinaryEvaluationCommittees_Teachers_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_AcademicHistories_AcademicHistoryId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_ExtraordinaryEvaluations_ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_AspNetUsers_UserId",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropTable(
                name: "OtherQualificationStudents");

            migrationBuilder.DropTable(
                name: "ExtraordinaryEvaluations",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "ScaleReportHistories",
                schema: "Scale");

            migrationBuilder.DropTable(
                name: "ScaleReportProfileDetails",
                schema: "Scale");

            migrationBuilder.DropTable(
                name: "OtherQualifications");

            migrationBuilder.DropTable(
                name: "ScaleReportProfiles",
                schema: "Scale");

            migrationBuilder.DropIndex(
                name: "IX_Invoices_UserId",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropIndex(
                name: "IX_ExtraordinaryEvaluationStudents_AcademicHistoryId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropIndex(
                name: "IX_ExtraordinaryEvaluationStudents_ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropIndex(
                name: "IX_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropIndex(
                name: "IX_ExtraordinaryEvaluationCommittees_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropIndex(
                name: "IX_EvaluationReports_TermId",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropIndex(
                name: "IX_Incomes_RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropColumn(
                name: "PdfTemplate",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Intranet",
                table: "Invoices");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropColumn(
                name: "IgvAmount",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropColumn(
                name: "Quantity",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropColumn(
                name: "SubTotal",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropColumn(
                name: "Total",
                schema: "Intranet",
                table: "InvoiceDetails");

            migrationBuilder.DropColumn(
                name: "AcademicHistoryId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents");

            migrationBuilder.DropColumn(
                name: "ExtraordinaryEvaluationId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Intranet",
                table: "EvaluationReports");

            migrationBuilder.DropColumn(
                name: "RequiredCredits",
                schema: "Enrollment",
                table: "Curriculums");

            migrationBuilder.DropColumn(
                name: "RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                schema: "Intranet",
                table: "InvoiceDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "CourseId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "File",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Resolution",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ExtraordinaryEvaluationStudentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "ScaleReportRecords",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Charge = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Destiny = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IssueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScaleReportRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScaleReportRecords_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScaleReportSectionRecords",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ScaleReportRecordId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Section = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScaleReportSectionRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScaleReportSectionRecords_ScaleReportRecords_ScaleReportRecordId",
                        column: x => x.ScaleReportRecordId,
                        principalSchema: "Scale",
                        principalTable: "ScaleReportRecords",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_CourseId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationStudents_TermId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluationStudentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                column: "ExtraordinaryEvaluationStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ScaleReportRecords_UserId",
                schema: "Scale",
                table: "ScaleReportRecords",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ScaleReportSectionRecords_ScaleReportRecordId",
                schema: "Scale",
                table: "ScaleReportSectionRecords",
                column: "ScaleReportRecordId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraordinaryEvaluationCommittees_ExtraordinaryEvaluationStudents_ExtraordinaryEvaluationStudentId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationCommittees",
                column: "ExtraordinaryEvaluationStudentId",
                principalSchema: "Intranet",
                principalTable: "ExtraordinaryEvaluationStudents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_Courses_CourseId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "CourseId",
                principalSchema: "Enrollment",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_Teachers_TeacherId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtraordinaryEvaluationStudents_Terms_TermId",
                schema: "Intranet",
                table: "ExtraordinaryEvaluationStudents",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
