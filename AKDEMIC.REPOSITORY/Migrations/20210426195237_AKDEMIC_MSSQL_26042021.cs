using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_26042021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "OrderByFaculty",
                schema: "Portal",
                table: "SessionRecords",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Portal",
                table: "SessionRecordFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Portal",
                table: "SessionRecordFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Date",
                schema: "Portal",
                table: "SessionRecordFiles",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "FacultyId",
                schema: "Portal",
                table: "SessionRecordFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Portal",
                table: "SessionRecordFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Portal",
                table: "SessionRecordFiles",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CulturalActivityFiles",
                schema: "Evaluation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CulturalActivityId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CulturalActivityFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CulturalActivityFiles_CulturalActivities_CulturalActivityId",
                        column: x => x.CulturalActivityId,
                        principalSchema: "Evaluation",
                        principalTable: "CulturalActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkerTechnicalStudies_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                column: "StudyDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerTechnicalStudies_StudyDistrictId",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                column: "StudyDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerTechnicalStudies_StudyProvinceId",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                column: "StudyProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerSchoolDegrees_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                column: "StudyDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerSchoolDegrees_StudyDistrictId",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                column: "StudyDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerSchoolDegrees_StudyProvinceId",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                column: "StudyProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerProfessionalTitles_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                column: "StudyDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerProfessionalTitles_StudyDistrictId",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                column: "StudyDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerProfessionalTitles_StudyProvinceId",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                column: "StudyProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerMasterDegrees_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                column: "StudyDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerMasterDegrees_StudyDistrictId",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                column: "StudyDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerMasterDegrees_StudyProvinceId",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                column: "StudyProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerDoctoralDegrees_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                column: "StudyDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerDoctoralDegrees_StudyDistrictId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                column: "StudyDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerDoctoralDegrees_StudyProvinceId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                column: "StudyProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerBachelorDegrees_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                column: "StudyDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerBachelorDegrees_StudyDistrictId",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                column: "StudyDistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerBachelorDegrees_StudyProvinceId",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                column: "StudyProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionRecordFiles_FacultyId",
                schema: "Portal",
                table: "SessionRecordFiles",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_CulturalActivityFiles_CulturalActivityId",
                schema: "Evaluation",
                table: "CulturalActivityFiles",
                column: "CulturalActivityId");

            migrationBuilder.AddForeignKey(
                name: "FK_SessionRecordFiles_Faculties_FacultyId",
                schema: "Portal",
                table: "SessionRecordFiles",
                column: "FacultyId",
                principalSchema: "Enrollment",
                principalTable: "Faculties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerBachelorDegrees_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                column: "StudyDepartmentId",
                principalSchema: "Generals",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerBachelorDegrees_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                column: "StudyDistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerBachelorDegrees_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                column: "StudyProvinceId",
                principalSchema: "Generals",
                principalTable: "Provinces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerDoctoralDegrees_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                column: "StudyDepartmentId",
                principalSchema: "Generals",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerDoctoralDegrees_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                column: "StudyDistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerDoctoralDegrees_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                column: "StudyProvinceId",
                principalSchema: "Generals",
                principalTable: "Provinces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerMasterDegrees_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                column: "StudyDepartmentId",
                principalSchema: "Generals",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerMasterDegrees_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                column: "StudyDistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerMasterDegrees_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                column: "StudyProvinceId",
                principalSchema: "Generals",
                principalTable: "Provinces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerProfessionalTitles_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                column: "StudyDepartmentId",
                principalSchema: "Generals",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerProfessionalTitles_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                column: "StudyDistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerProfessionalTitles_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                column: "StudyProvinceId",
                principalSchema: "Generals",
                principalTable: "Provinces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerSchoolDegrees_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                column: "StudyDepartmentId",
                principalSchema: "Generals",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerSchoolDegrees_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                column: "StudyDistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerSchoolDegrees_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerSchoolDegrees",
                column: "StudyProvinceId",
                principalSchema: "Generals",
                principalTable: "Provinces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerTechnicalStudies_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                column: "StudyDepartmentId",
                principalSchema: "Generals",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerTechnicalStudies_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                column: "StudyDistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerTechnicalStudies_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerTechnicalStudies",
                column: "StudyProvinceId",
                principalSchema: "Generals",
                principalTable: "Provinces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessionRecordFiles_Faculties_FacultyId",
                schema: "Portal",
                table: "SessionRecordFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerBachelorDegrees_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerBachelorDegrees_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerBachelorDegrees_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerDoctoralDegrees_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerDoctoralDegrees_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerDoctoralDegrees_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerMasterDegrees_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerMasterDegrees_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerMasterDegrees_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerProfessionalTitles_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerProfessionalTitles_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerProfessionalTitles_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerSchoolDegrees_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerSchoolDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerSchoolDegrees_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerSchoolDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerSchoolDegrees_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerSchoolDegrees");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerTechnicalStudies_Departments_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerTechnicalStudies");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerTechnicalStudies_Districts_StudyDistrictId",
                schema: "Scale",
                table: "WorkerTechnicalStudies");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerTechnicalStudies_Provinces_StudyProvinceId",
                schema: "Scale",
                table: "WorkerTechnicalStudies");

            migrationBuilder.DropTable(
                name: "CulturalActivityFiles",
                schema: "Evaluation");

            migrationBuilder.DropIndex(
                name: "IX_WorkerTechnicalStudies_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerTechnicalStudies");

            migrationBuilder.DropIndex(
                name: "IX_WorkerTechnicalStudies_StudyDistrictId",
                schema: "Scale",
                table: "WorkerTechnicalStudies");

            migrationBuilder.DropIndex(
                name: "IX_WorkerTechnicalStudies_StudyProvinceId",
                schema: "Scale",
                table: "WorkerTechnicalStudies");

            migrationBuilder.DropIndex(
                name: "IX_WorkerSchoolDegrees_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerSchoolDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerSchoolDegrees_StudyDistrictId",
                schema: "Scale",
                table: "WorkerSchoolDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerSchoolDegrees_StudyProvinceId",
                schema: "Scale",
                table: "WorkerSchoolDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerProfessionalTitles_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropIndex(
                name: "IX_WorkerProfessionalTitles_StudyDistrictId",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropIndex(
                name: "IX_WorkerProfessionalTitles_StudyProvinceId",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropIndex(
                name: "IX_WorkerMasterDegrees_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerMasterDegrees_StudyDistrictId",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerMasterDegrees_StudyProvinceId",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerDoctoralDegrees_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerDoctoralDegrees_StudyDistrictId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerDoctoralDegrees_StudyProvinceId",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerBachelorDegrees_StudyDepartmentId",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerBachelorDegrees_StudyDistrictId",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropIndex(
                name: "IX_WorkerBachelorDegrees_StudyProvinceId",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropIndex(
                name: "IX_SessionRecordFiles_FacultyId",
                schema: "Portal",
                table: "SessionRecordFiles");

            migrationBuilder.DropColumn(
                name: "OrderByFaculty",
                schema: "Portal",
                table: "SessionRecords");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Portal",
                table: "SessionRecordFiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Portal",
                table: "SessionRecordFiles");

            migrationBuilder.DropColumn(
                name: "Date",
                schema: "Portal",
                table: "SessionRecordFiles");

            migrationBuilder.DropColumn(
                name: "FacultyId",
                schema: "Portal",
                table: "SessionRecordFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Portal",
                table: "SessionRecordFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Portal",
                table: "SessionRecordFiles");
        }
    }
}
