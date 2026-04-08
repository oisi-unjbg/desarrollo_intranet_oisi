using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_25092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cicle",
                schema: "Intranet",
                table: "ExternalPersons");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "Intranet",
                table: "ExternalPersons");

            migrationBuilder.DropColumn(
                name: "Faculty",
                schema: "Intranet",
                table: "ExternalPersons");

            migrationBuilder.RenameTable(
                name: "CategorizationLevelHeaders",
                schema: "CategorizationLevelHeader",
                newName: "CategorizationLevelHeaders",
                newSchema: "InstitutionalWelfare");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Tutoring",
                table: "TutoringAnnouncements",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Target",
                schema: "TeachingManagement",
                table: "PerformanceEvaluations",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<Guid>(
                name: "MedicalDiagnosisId",
                schema: "Intranet",
                table: "TopicConsults",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Commentary",
                schema: "Intranet",
                table: "ExternalPersons",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Dni",
                schema: "Intranet",
                table: "ExternalPersons",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Phone",
                schema: "Intranet",
                table: "ExternalPersons",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalMeritType",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<byte>(
                name: "SisfohClasification",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "SisfohConstancy",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ConceptId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CardPaymentHeaders",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    PurchaseNumber = table.Column<int>(nullable: false),
                    TotalAmount = table.Column<decimal>(nullable: false),
                    ClientIp = table.Column<string>(nullable: true),
                    CardHolderName = table.Column<string>(nullable: true),
                    CardHolderLastName = table.Column<string>(nullable: true),
                    CardHolderEmail = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    Currency = table.Column<string>(nullable: true),
                    TokenId = table.Column<string>(nullable: true),
                    TraceNumber = table.Column<string>(nullable: true),
                    TransactionId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardPaymentHeaders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MedicalDiagnostics",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalDiagnostics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CardPaymentDetails",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ConceptId = table.Column<Guid>(nullable: false),
                    CardPaymentHeaderId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CardPaymentDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CardPaymentDetails_CardPaymentHeaders_CardPaymentHeaderId",
                        column: x => x.CardPaymentHeaderId,
                        principalSchema: "EconomicManagement",
                        principalTable: "CardPaymentHeaders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CardPaymentDetails_Concepts_ConceptId",
                        column: x => x.ConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TopicConsults_MedicalDiagnosisId",
                schema: "Intranet",
                table: "TopicConsults",
                column: "MedicalDiagnosisId");

            migrationBuilder.CreateIndex(
                name: "IX_ExternalProcedures_ConceptId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures",
                column: "ConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_CardPaymentDetails_CardPaymentHeaderId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails",
                column: "CardPaymentHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_CardPaymentDetails_ConceptId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails",
                column: "ConceptId");

            migrationBuilder.AddForeignKey(
                name: "FK_ExternalProcedures_Concepts_ConceptId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures",
                column: "ConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TopicConsults_MedicalDiagnostics_MedicalDiagnosisId",
                schema: "Intranet",
                table: "TopicConsults",
                column: "MedicalDiagnosisId",
                principalSchema: "InstitutionalWelfare",
                principalTable: "MedicalDiagnostics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExternalProcedures_Concepts_ConceptId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures");

            migrationBuilder.DropForeignKey(
                name: "FK_TopicConsults_MedicalDiagnostics_MedicalDiagnosisId",
                schema: "Intranet",
                table: "TopicConsults");

            migrationBuilder.DropTable(
                name: "CardPaymentDetails",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "MedicalDiagnostics",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "CardPaymentHeaders",
                schema: "EconomicManagement");

            migrationBuilder.DropIndex(
                name: "IX_TopicConsults_MedicalDiagnosisId",
                schema: "Intranet",
                table: "TopicConsults");

            migrationBuilder.DropIndex(
                name: "IX_ExternalProcedures_ConceptId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Tutoring",
                table: "TutoringAnnouncements");

            migrationBuilder.DropColumn(
                name: "Target",
                schema: "TeachingManagement",
                table: "PerformanceEvaluations");

            migrationBuilder.DropColumn(
                name: "MedicalDiagnosisId",
                schema: "Intranet",
                table: "TopicConsults");

            migrationBuilder.DropColumn(
                name: "Commentary",
                schema: "Intranet",
                table: "ExternalPersons");

            migrationBuilder.DropColumn(
                name: "Dni",
                schema: "Intranet",
                table: "ExternalPersons");

            migrationBuilder.DropColumn(
                name: "Phone",
                schema: "Intranet",
                table: "ExternalPersons");

            migrationBuilder.DropColumn(
                name: "TotalMeritType",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "SisfohClasification",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents");

            migrationBuilder.DropColumn(
                name: "SisfohConstancy",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents");

            migrationBuilder.DropColumn(
                name: "ConceptId",
                schema: "DocumentaryProcedure",
                table: "ExternalProcedures");

            migrationBuilder.EnsureSchema(
                name: "CategorizationLevelHeader");

            migrationBuilder.RenameTable(
                name: "CategorizationLevelHeaders",
                schema: "InstitutionalWelfare",
                newName: "CategorizationLevelHeaders",
                newSchema: "CategorizationLevelHeader");

            migrationBuilder.AddColumn<int>(
                name: "Cicle",
                schema: "Intranet",
                table: "ExternalPersons",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "Intranet",
                table: "ExternalPersons",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Faculty",
                schema: "Intranet",
                table: "ExternalPersons",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
