using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_18112020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "FileExtension",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<Guid>(
                name: "MedicalRecordId",
                schema: "Generals",
                table: "Students",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VirtualHours",
                schema: "Enrollment",
                table: "CourseUnits",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "MedicalRecords",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Religion = table.Column<string>(nullable: true),
                    HasDrugAllergy = table.Column<bool>(nullable: false),
                    DrugAllergyDescription = table.Column<string>(nullable: true),
                    BloodTypeKnowledge = table.Column<bool>(nullable: false),
                    BloodType = table.Column<int>(nullable: false),
                    RhFactor = table.Column<int>(nullable: false),
                    Smoke = table.Column<int>(nullable: false),
                    Liqueur = table.Column<int>(nullable: false),
                    BloodTransfusions = table.Column<int>(nullable: false),
                    InfectiousDiseases = table.Column<int>(nullable: false),
                    CompleteVaccinations = table.Column<int>(nullable: false),
                    ChronicDiseases = table.Column<int>(nullable: false),
                    Disability = table.Column<int>(nullable: false),
                    Accidents = table.Column<int>(nullable: false),
                    Intoxications = table.Column<int>(nullable: false),
                    SurgeryOrHospitalization = table.Column<int>(nullable: false),
                    TakeMedication = table.Column<int>(nullable: false),
                    PsychologicalProblems = table.Column<int>(nullable: false),
                    OtherDiseaseDescription = table.Column<string>(nullable: true),
                    Diabetes = table.Column<int>(nullable: false),
                    Obesity = table.Column<int>(nullable: false),
                    Cardiovascular = table.Column<int>(nullable: false),
                    Allergy = table.Column<int>(nullable: false),
                    Infections = table.Column<int>(nullable: false),
                    Cancer = table.Column<int>(nullable: false),
                    HomePsychologicalProblems = table.Column<int>(nullable: false),
                    AlcoholOrDrugs = table.Column<int>(nullable: false),
                    DomesticViolence = table.Column<int>(nullable: false),
                    HomeOtherDiseaseDescription = table.Column<string>(nullable: true),
                    SadEmotionalLevel = table.Column<int>(nullable: false),
                    FeelMorningLevel = table.Column<int>(nullable: false),
                    CryEmotionalLevel = table.Column<int>(nullable: false),
                    NightDreamProblemLevel = table.Column<int>(nullable: false),
                    SameEmotionLevel = table.Column<int>(nullable: false),
                    SexEnjoyLevel = table.Column<int>(nullable: false),
                    WeightKnowledgeLevel = table.Column<int>(nullable: false),
                    ConstipationProblemLevel = table.Column<int>(nullable: false),
                    HeartProblemLevel = table.Column<int>(nullable: false),
                    TirednessLevel = table.Column<int>(nullable: false),
                    ClearMindLevel = table.Column<int>(nullable: false),
                    RythmChangeLevel = table.Column<int>(nullable: false),
                    AgitatedLevel = table.Column<int>(nullable: false),
                    HopefulLevel = table.Column<int>(nullable: false),
                    IrritationLevel = table.Column<int>(nullable: false),
                    VelocityDecisionLevel = table.Column<int>(nullable: false),
                    UsefulLevel = table.Column<int>(nullable: false),
                    SatisfactionLevel = table.Column<int>(nullable: false),
                    SuicideLevel = table.Column<int>(nullable: false),
                    EnjoymentLevel = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecords", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_MedicalRecordId",
                schema: "Generals",
                table: "Students",
                column: "MedicalRecordId");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_MedicalRecords_MedicalRecordId",
                schema: "Generals",
                table: "Students",
                column: "MedicalRecordId",
                principalSchema: "InstitutionalWelfare",
                principalTable: "MedicalRecords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_MedicalRecords_MedicalRecordId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropTable(
                name: "MedicalRecords",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropIndex(
                name: "IX_Students_MedicalRecordId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "FileExtension",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "MedicalRecordId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "VirtualHours",
                schema: "Enrollment",
                table: "CourseUnits");
        }
    }
}
