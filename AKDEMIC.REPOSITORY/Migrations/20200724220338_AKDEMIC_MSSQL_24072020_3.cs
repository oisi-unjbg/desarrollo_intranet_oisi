using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_24072020_3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_WorkerTechnicalStudies_StudyCountryId",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                column: "StudyCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerSecondSpecialties_StudyCountryId",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                column: "StudyCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerSchoolDegrees_StudyCountryId",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                column: "StudyCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerProfessionalTitles_StudyCountryId",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                column: "StudyCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerProfessionalSchools_StudyCountryId",
                schema: "Scale",
                table: "WorkerProfessionalSchools",
                column: "StudyCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerMasterDegrees_StudyCountryId",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                column: "StudyCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerDoctoralDegrees_StudyCountryId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                column: "StudyCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerDiplomates_StudyCountryId",
                schema: "Scale",
                table: "WorkerDiplomates",
                column: "StudyCountryId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerBachelorDegrees_StudyCountryId",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                column: "StudyCountryId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerBachelorDegrees_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                column: "StudyCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerDiplomates_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerDiplomates",
                column: "StudyCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerDoctoralDegrees_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                column: "StudyCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerMasterDegrees_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                column: "StudyCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerProfessionalSchools_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerProfessionalSchools",
                column: "StudyCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerProfessionalTitles_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                column: "StudyCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerSchoolDegrees_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                column: "StudyCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerSecondSpecialties_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                column: "StudyCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerTechnicalStudies_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                column: "StudyCountryId",
                principalSchema: "Generals",
                principalTable: "Countries",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkerBachelorDegrees_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerDiplomates_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerDiplomates");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerDoctoralDegrees_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerMasterDegrees_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerProfessionalSchools_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerProfessionalSchools");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerProfessionalTitles_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerSchoolDegrees_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerSchoolDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerSecondSpecialties_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerSecondSpecialties");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerTechnicalStudies_Countries_StudyCountryId",
                schema: "Scale",
                table: "WorkerTechnicalStudies");

            migrationBuilder.DropIndex(
                name: "IX_WorkerTechnicalStudies_StudyCountryId",
                schema: "Scale",
                table: "WorkerTechnicalStudies");

            migrationBuilder.DropIndex(
                name: "IX_WorkerSecondSpecialties_StudyCountryId",
                schema: "Scale",
                table: "WorkerSecondSpecialties");

            migrationBuilder.DropIndex(
                name: "IX_WorkerSchoolDegrees_StudyCountryId",
                schema: "Scale",
                table: "WorkerSchoolDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerProfessionalTitles_StudyCountryId",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropIndex(
                name: "IX_WorkerProfessionalSchools_StudyCountryId",
                schema: "Scale",
                table: "WorkerProfessionalSchools");

            migrationBuilder.DropIndex(
                name: "IX_WorkerMasterDegrees_StudyCountryId",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerDoctoralDegrees_StudyCountryId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerDiplomates_StudyCountryId",
                schema: "Scale",
                table: "WorkerDiplomates");

            migrationBuilder.DropIndex(
                name: "IX_WorkerBachelorDegrees_StudyCountryId",
                schema: "Scale",
                table: "WorkerBachelorDegrees");
        }
    }
}
