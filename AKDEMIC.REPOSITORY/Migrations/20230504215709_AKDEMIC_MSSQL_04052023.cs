using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_04052023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DisapprovedCourseConcepts_PaymentCategories_PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_AdmissionTypes_AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_PaymentCategories_PaymentCategoryId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropTable(
                name: "PaymentCategories",
                schema: "EconomicManagement");

            migrationBuilder.DropIndex(
                name: "IX_DisapprovedCourseConcepts_PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts");

            migrationBuilder.DropColumn(
                name: "End",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "Start",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "Vacancies",
                schema: "ContinuingEducation",
                table: "FormationCourses");

            migrationBuilder.DropColumn(
                name: "PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts");

            migrationBuilder.RenameColumn(
                name: "PaymentCategoryId",
                schema: "Generals",
                table: "Students",
                newName: "StudentScaleId");

            migrationBuilder.RenameIndex(
                name: "IX_Students_PaymentCategoryId",
                schema: "Generals",
                table: "Students",
                newName: "IX_Students_StudentScaleId");

            migrationBuilder.RenameColumn(
                name: "Presentation",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                newName: "PresentationUrl");

            migrationBuilder.RenameColumn(
                name: "Image",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                newName: "StudentScaleId");

            migrationBuilder.RenameIndex(
                name: "IX_EnrollmentFees_AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                newName: "IX_EnrollmentFees_StudentScaleId");

            migrationBuilder.AddColumn<string>(
                name: "TrainingDocumentUrl",
                schema: "Scale",
                table: "WorkerTrainings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "FormationSections",
                schema: "ContinuingEducation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InscriptionStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InscriptionEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClassStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClassEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Vacancies = table.Column<int>(type: "int", nullable: false),
                    CourseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormationSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormationSections_FormationCourses_CourseId",
                        column: x => x.CourseId,
                        principalSchema: "ContinuingEducation",
                        principalTable: "FormationCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentScales",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentScales", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFees_CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "CampusId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFees_CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_EnrollmentFees_ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "ConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_FormationSections_CourseId",
                schema: "ContinuingEducation",
                table: "FormationSections",
                column: "CourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_Campuses_CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "CampusId",
                principalSchema: "Enrollment",
                principalTable: "Campuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_Careers_CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_Concepts_ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "ConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_StudentScales_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "StudentScaleId",
                principalSchema: "Generals",
                principalTable: "StudentScales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_StudentScales_StudentScaleId",
                schema: "Generals",
                table: "Students",
                column: "StudentScaleId",
                principalSchema: "Generals",
                principalTable: "StudentScales",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_Campuses_CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_Careers_CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_Concepts_ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_EnrollmentFees_StudentScales_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_StudentScales_StudentScaleId",
                schema: "Generals",
                table: "Students");

            migrationBuilder.DropTable(
                name: "FormationSections",
                schema: "ContinuingEducation");

            migrationBuilder.DropTable(
                name: "StudentScales",
                schema: "Generals");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentFees_CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentFees_CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropIndex(
                name: "IX_EnrollmentFees_ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "TrainingDocumentUrl",
                schema: "Scale",
                table: "WorkerTrainings");

            migrationBuilder.DropColumn(
                name: "CampusId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "CareerId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.DropColumn(
                name: "ConceptId",
                schema: "Enrollment",
                table: "EnrollmentFees");

            migrationBuilder.RenameColumn(
                name: "StudentScaleId",
                schema: "Generals",
                table: "Students",
                newName: "PaymentCategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Students_StudentScaleId",
                schema: "Generals",
                table: "Students",
                newName: "IX_Students_PaymentCategoryId");

            migrationBuilder.RenameColumn(
                name: "PresentationUrl",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                newName: "Presentation");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                newName: "Image");

            migrationBuilder.RenameColumn(
                name: "StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                newName: "AdmissionTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_EnrollmentFees_StudentScaleId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                newName: "IX_EnrollmentFees_AdmissionTypeId");

            migrationBuilder.AddColumn<DateTime>(
                name: "End",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "Start",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<byte>(
                name: "Vacancies",
                schema: "ContinuingEducation",
                table: "FormationCourses",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PaymentCategories",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EntrantEnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ExtemporaneousEnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SpecialEnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UnbeatenEnrollmentConceptId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_EnrollmentConceptId",
                        column: x => x.EnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_EntrantEnrollmentConceptId",
                        column: x => x.EntrantEnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_ExtemporaneousEnrollmentConceptId",
                        column: x => x.ExtemporaneousEnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_SpecialEnrollmentConceptId",
                        column: x => x.SpecialEnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PaymentCategories_Concepts_UnbeatenEnrollmentConceptId",
                        column: x => x.UnbeatenEnrollmentConceptId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Concepts",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DisapprovedCourseConcepts_PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts",
                column: "PaymentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_EnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "EnrollmentConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_EntrantEnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "EntrantEnrollmentConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_ExtemporaneousEnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "ExtemporaneousEnrollmentConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_SpecialEnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "SpecialEnrollmentConceptId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentCategories_UnbeatenEnrollmentConceptId",
                schema: "EconomicManagement",
                table: "PaymentCategories",
                column: "UnbeatenEnrollmentConceptId");

            migrationBuilder.AddForeignKey(
                name: "FK_DisapprovedCourseConcepts_PaymentCategories_PaymentCategoryId",
                schema: "Enrollment",
                table: "DisapprovedCourseConcepts",
                column: "PaymentCategoryId",
                principalSchema: "EconomicManagement",
                principalTable: "PaymentCategories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EnrollmentFees_AdmissionTypes_AdmissionTypeId",
                schema: "Enrollment",
                table: "EnrollmentFees",
                column: "AdmissionTypeId",
                principalSchema: "Admission",
                principalTable: "AdmissionTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_PaymentCategories_PaymentCategoryId",
                schema: "Generals",
                table: "Students",
                column: "PaymentCategoryId",
                principalSchema: "EconomicManagement",
                principalTable: "PaymentCategories",
                principalColumn: "Id");
        }
    }
}
