using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_24052022 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TeachingLoadSubTypeId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AcademicDepartmentCoordinatorId",
                schema: "Scale",
                table: "AcademicDepartments",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Intranet",
                table: "PettyCash",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Intranet",
                table: "PettyCash",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "PettyCash",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "PettyCash",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                schema: "Evaluation",
                table: "CulturalActivities",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<Guid>(
                name: "CareerId",
                schema: "Evaluation",
                table: "CulturalActivities",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<bool>(
                name: "Enabled",
                schema: "DocumentaryProcedure",
                table: "Procedures",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicProgramId",
                schema: "Admission",
                table: "Vacants",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CampusId",
                schema: "Admission",
                table: "CareerApplicationTerms",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ForExam",
                schema: "Admission",
                table: "ApplicationTermCampuses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ToApply",
                schema: "Admission",
                table: "ApplicationTermCampuses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Admission",
                table: "AdmissionRequirements",
                maxLength: 400,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.CreateTable(
                name: "UserSuggestions",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RelationId = table.Column<string>(maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Title = table.Column<string>(maxLength: 300, nullable: true),
                    Description = table.Column<string>(maxLength: 900, nullable: true),
                    UserId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSuggestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserSuggestions_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExtraTeachingLoads",
                schema: "TeachingManagement",
                columns: table => new
                {
                    TeacherId = table.Column<string>(nullable: false),
                    TermId = table.Column<Guid>(nullable: false),
                    EvaluationHours = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraTeachingLoads", x => new { x.TeacherId, x.TermId });
                    table.ForeignKey(
                        name: "FK_ExtraTeachingLoads_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExtraTeachingLoads_Terms_TermId",
                        column: x => x.TermId,
                        principalSchema: "Enrollment",
                        principalTable: "Terms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NonTeachingLoadActivities",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    NonTeachingLoadId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Completed = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NonTeachingLoadActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NonTeachingLoadActivities_NonTeachingLoads_NonTeachingLoadId",
                        column: x => x.NonTeachingLoadId,
                        principalSchema: "TeachingManagement",
                        principalTable: "NonTeachingLoads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NonTeachingLoadDeliverables",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    NonTeachingLoadId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NonTeachingLoadDeliverables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NonTeachingLoadDeliverables_NonTeachingLoads_NonTeachingLoadId",
                        column: x => x.NonTeachingLoadId,
                        principalSchema: "TeachingManagement",
                        principalTable: "NonTeachingLoads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TeachingLoadSubTypes",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    TeachingLoadTypeId = table.Column<Guid>(nullable: false),
                    FixedTime = table.Column<bool>(nullable: false),
                    MinHours = table.Column<int>(nullable: true),
                    MaxHours = table.Column<int>(nullable: false),
                    Enabled = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeachingLoadSubTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeachingLoadSubTypes_TeachingLoadTypes_TeachingLoadTypeId",
                        column: x => x.TeachingLoadTypeId,
                        principalSchema: "TeachingManagement",
                        principalTable: "TeachingLoadTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NonTeachingLoads_TeachingLoadSubTypeId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads",
                column: "TeachingLoadSubTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicDepartments_AcademicDepartmentCoordinatorId",
                schema: "Scale",
                table: "AcademicDepartments",
                column: "AcademicDepartmentCoordinatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Vacants_AcademicProgramId",
                schema: "Admission",
                table: "Vacants",
                column: "AcademicProgramId");

            migrationBuilder.CreateIndex(
                name: "IX_CareerApplicationTerms_CampusId",
                schema: "Admission",
                table: "CareerApplicationTerms",
                column: "CampusId");

            migrationBuilder.CreateIndex(
                name: "IX_UserSuggestions_UserId",
                schema: "Generals",
                table: "UserSuggestions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraTeachingLoads_TermId",
                schema: "TeachingManagement",
                table: "ExtraTeachingLoads",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_NonTeachingLoadActivities_NonTeachingLoadId",
                schema: "TeachingManagement",
                table: "NonTeachingLoadActivities",
                column: "NonTeachingLoadId");

            migrationBuilder.CreateIndex(
                name: "IX_NonTeachingLoadDeliverables_NonTeachingLoadId",
                schema: "TeachingManagement",
                table: "NonTeachingLoadDeliverables",
                column: "NonTeachingLoadId");

            migrationBuilder.CreateIndex(
                name: "IX_TeachingLoadSubTypes_TeachingLoadTypeId",
                schema: "TeachingManagement",
                table: "TeachingLoadSubTypes",
                column: "TeachingLoadTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CareerApplicationTerms_Campuses_CampusId",
                schema: "Admission",
                table: "CareerApplicationTerms",
                column: "CampusId",
                principalSchema: "Enrollment",
                principalTable: "Campuses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vacants_AcademicPrograms_AcademicProgramId",
                schema: "Admission",
                table: "Vacants",
                column: "AcademicProgramId",
                principalSchema: "Generals",
                principalTable: "AcademicPrograms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicDepartments_AspNetUsers_AcademicDepartmentCoordinatorId",
                schema: "Scale",
                table: "AcademicDepartments",
                column: "AcademicDepartmentCoordinatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NonTeachingLoads_TeachingLoadSubTypes_TeachingLoadSubTypeId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads",
                column: "TeachingLoadSubTypeId",
                principalSchema: "TeachingManagement",
                principalTable: "TeachingLoadSubTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CareerApplicationTerms_Campuses_CampusId",
                schema: "Admission",
                table: "CareerApplicationTerms");

            migrationBuilder.DropForeignKey(
                name: "FK_Vacants_AcademicPrograms_AcademicProgramId",
                schema: "Admission",
                table: "Vacants");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicDepartments_AspNetUsers_AcademicDepartmentCoordinatorId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropForeignKey(
                name: "FK_NonTeachingLoads_TeachingLoadSubTypes_TeachingLoadSubTypeId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads");

            migrationBuilder.DropTable(
                name: "UserSuggestions",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "ExtraTeachingLoads",
                schema: "TeachingManagement");

            migrationBuilder.DropTable(
                name: "NonTeachingLoadActivities",
                schema: "TeachingManagement");

            migrationBuilder.DropTable(
                name: "NonTeachingLoadDeliverables",
                schema: "TeachingManagement");

            migrationBuilder.DropTable(
                name: "TeachingLoadSubTypes",
                schema: "TeachingManagement");

            migrationBuilder.DropIndex(
                name: "IX_NonTeachingLoads_TeachingLoadSubTypeId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads");

            migrationBuilder.DropIndex(
                name: "IX_AcademicDepartments_AcademicDepartmentCoordinatorId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropIndex(
                name: "IX_Vacants_AcademicProgramId",
                schema: "Admission",
                table: "Vacants");

            migrationBuilder.DropIndex(
                name: "IX_CareerApplicationTerms_CampusId",
                schema: "Admission",
                table: "CareerApplicationTerms");

            migrationBuilder.DropColumn(
                name: "TeachingLoadSubTypeId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads");

            migrationBuilder.DropColumn(
                name: "AcademicDepartmentCoordinatorId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Intranet",
                table: "PettyCash");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Intranet",
                table: "PettyCash");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Intranet",
                table: "PettyCash");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Intranet",
                table: "PettyCash");

            migrationBuilder.DropColumn(
                name: "Enabled",
                schema: "DocumentaryProcedure",
                table: "Procedures");

            migrationBuilder.DropColumn(
                name: "AcademicProgramId",
                schema: "Admission",
                table: "Vacants");

            migrationBuilder.DropColumn(
                name: "CampusId",
                schema: "Admission",
                table: "CareerApplicationTerms");

            migrationBuilder.DropColumn(
                name: "ForExam",
                schema: "Admission",
                table: "ApplicationTermCampuses");

            migrationBuilder.DropColumn(
                name: "ToApply",
                schema: "Admission",
                table: "ApplicationTermCampuses");

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                schema: "Evaluation",
                table: "CulturalActivities",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "CareerId",
                schema: "Evaluation",
                table: "CulturalActivities",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Admission",
                table: "AdmissionRequirements",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 400);
        }
    }
}
