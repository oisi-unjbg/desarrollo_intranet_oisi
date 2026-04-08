using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_18022021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContestStudents_Contests_ContestId",
                schema: "Laurassia",
                table: "ContestStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_ContestStudents_Students_StudentId",
                schema: "Laurassia",
                table: "ContestStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_DigitalResources_Careers_CareerId",
                schema: "TeachingManagement",
                table: "DigitalResources");

            migrationBuilder.DropTable(
                name: "ContestFiles",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "ContestStudentFiles",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_DigitalResources_CareerId",
                schema: "TeachingManagement",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "CareerId",
                schema: "TeachingManagement",
                table: "DigitalResources");

            migrationBuilder.DropColumn(
                name: "Requirements",
                schema: "Laurassia",
                table: "Contests");

            migrationBuilder.DropColumn(
                name: "SelecctionEnd",
                schema: "Laurassia",
                table: "Contests");

            migrationBuilder.DropColumn(
                name: "SelectionStart",
                schema: "Laurassia",
                table: "Contests");

            migrationBuilder.AlterColumn<string>(
                name: "Place",
                schema: "Laurassia",
                table: "ContestStudents",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "ContestStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "ContestStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "ContestStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "ContestStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Contests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Contests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Image",
                schema: "Laurassia",
                table: "Contests",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishDate",
                schema: "Laurassia",
                table: "Contests",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Contests",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Contests",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPrivate",
                schema: "JobExchange",
                table: "StudentExperiences",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Linkedin",
                schema: "JobExchange",
                table: "CurriculumVitaes",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CurriculumId",
                schema: "Intranet",
                table: "AcademicHistories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QualityCoordinatorId",
                schema: "Generals",
                table: "Careers",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DependencyParentId",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "ExtraCreditConfigurations",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    MeritType = table.Column<int>(nullable: true),
                    AverageGradeStart = table.Column<decimal>(nullable: true),
                    AverageGradeEnd = table.Column<decimal>(nullable: true),
                    Credits = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraCreditConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserLogins",
                schema: "Generals",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    System = table.Column<byte>(nullable: false),
                    FirstLogin = table.Column<DateTime>(nullable: false),
                    LastLogin = table.Column<DateTime>(nullable: false),
                    Ip = table.Column<string>(nullable: true),
                    UserAgent = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserLogins", x => new { x.UserId, x.System });
                    table.ForeignKey(
                        name: "FK_UserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContestRequirements",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ContestId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestRequirements_Contests_ContestId",
                        column: x => x.ContestId,
                        principalSchema: "Laurassia",
                        principalTable: "Contests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransparencySubMenus",
                schema: "Portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Menu = table.Column<byte>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Url = table.Column<string>(nullable: true),
                    Content = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransparencySubMenus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DigitalResourceCareers",
                schema: "TeachingManagement",
                columns: table => new
                {
                    CareerId = table.Column<Guid>(nullable: false),
                    DigitalResourceId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DigitalResourceCareers", x => new { x.DigitalResourceId, x.CareerId });
                    table.ForeignKey(
                        name: "FK_DigitalResourceCareers_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DigitalResourceCareers_DigitalResources_DigitalResourceId",
                        column: x => x.DigitalResourceId,
                        principalSchema: "TeachingManagement",
                        principalTable: "DigitalResources",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ContestStudentRequirements",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ContestStudentId = table.Column<Guid>(nullable: false),
                    ContestRequirementId = table.Column<Guid>(nullable: false),
                    Approved = table.Column<bool>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestStudentRequirements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestStudentRequirements_ContestRequirements_ContestRequirementId",
                        column: x => x.ContestRequirementId,
                        principalSchema: "Laurassia",
                        principalTable: "ContestRequirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContestStudentRequirements_ContestStudents_ContestStudentId",
                        column: x => x.ContestStudentId,
                        principalSchema: "Laurassia",
                        principalTable: "ContestStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransparencySubMenuFiles",
                schema: "Portal",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TransparencySubMenuId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Url = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransparencySubMenuFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransparencySubMenuFiles_TransparencySubMenus_TransparencySubMenuId",
                        column: x => x.TransparencySubMenuId,
                        principalSchema: "Portal",
                        principalTable: "TransparencySubMenus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicHistories_CurriculumId",
                schema: "Intranet",
                table: "AcademicHistories",
                column: "CurriculumId");

            migrationBuilder.CreateIndex(
                name: "IX_Careers_QualityCoordinatorId",
                schema: "Generals",
                table: "Careers",
                column: "QualityCoordinatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestRequirements_ContestId",
                schema: "Laurassia",
                table: "ContestRequirements",
                column: "ContestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestStudentRequirements_ContestRequirementId",
                schema: "Laurassia",
                table: "ContestStudentRequirements",
                column: "ContestRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestStudentRequirements_ContestStudentId",
                schema: "Laurassia",
                table: "ContestStudentRequirements",
                column: "ContestStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TransparencySubMenuFiles_TransparencySubMenuId",
                schema: "Portal",
                table: "TransparencySubMenuFiles",
                column: "TransparencySubMenuId");

            migrationBuilder.CreateIndex(
                name: "IX_DigitalResourceCareers_CareerId",
                schema: "TeachingManagement",
                table: "DigitalResourceCareers",
                column: "CareerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Careers_AspNetUsers_QualityCoordinatorId",
                schema: "Generals",
                table: "Careers",
                column: "QualityCoordinatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicHistories_Curriculums_CurriculumId",
                schema: "Intranet",
                table: "AcademicHistories",
                column: "CurriculumId",
                principalSchema: "Enrollment",
                principalTable: "Curriculums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContestStudents_Contests_ContestId",
                schema: "Laurassia",
                table: "ContestStudents",
                column: "ContestId",
                principalSchema: "Laurassia",
                principalTable: "Contests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ContestStudents_Students_StudentId",
                schema: "Laurassia",
                table: "ContestStudents",
                column: "StudentId",
                principalSchema: "Generals",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Careers_AspNetUsers_QualityCoordinatorId",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicHistories_Curriculums_CurriculumId",
                schema: "Intranet",
                table: "AcademicHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_ContestStudents_Contests_ContestId",
                schema: "Laurassia",
                table: "ContestStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_ContestStudents_Students_StudentId",
                schema: "Laurassia",
                table: "ContestStudents");

            migrationBuilder.DropTable(
                name: "ExtraCreditConfigurations",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "UserLogins",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "ContestStudentRequirements",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "TransparencySubMenuFiles",
                schema: "Portal");

            migrationBuilder.DropTable(
                name: "DigitalResourceCareers",
                schema: "TeachingManagement");

            migrationBuilder.DropTable(
                name: "ContestRequirements",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "TransparencySubMenus",
                schema: "Portal");

            migrationBuilder.DropIndex(
                name: "IX_AcademicHistories_CurriculumId",
                schema: "Intranet",
                table: "AcademicHistories");

            migrationBuilder.DropIndex(
                name: "IX_Careers_QualityCoordinatorId",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "ContestStudents");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "ContestStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "ContestStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "ContestStudents");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Contests");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Contests");

            migrationBuilder.DropColumn(
                name: "Image",
                schema: "Laurassia",
                table: "Contests");

            migrationBuilder.DropColumn(
                name: "PublishDate",
                schema: "Laurassia",
                table: "Contests");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Contests");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Contests");

            migrationBuilder.DropColumn(
                name: "IsPrivate",
                schema: "JobExchange",
                table: "StudentExperiences");

            migrationBuilder.DropColumn(
                name: "Linkedin",
                schema: "JobExchange",
                table: "CurriculumVitaes");

            migrationBuilder.DropColumn(
                name: "CurriculumId",
                schema: "Intranet",
                table: "AcademicHistories");

            migrationBuilder.DropColumn(
                name: "QualityCoordinatorId",
                schema: "Generals",
                table: "Careers");

            migrationBuilder.DropColumn(
                name: "DependencyParentId",
                schema: "DocumentaryProcedure",
                table: "UserInternalProcedures");

            migrationBuilder.AddColumn<Guid>(
                name: "CareerId",
                schema: "TeachingManagement",
                table: "DigitalResources",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<int>(
                name: "Place",
                schema: "Laurassia",
                table: "ContestStudents",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Requirements",
                schema: "Laurassia",
                table: "Contests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SelecctionEnd",
                schema: "Laurassia",
                table: "Contests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "SelectionStart",
                schema: "Laurassia",
                table: "Contests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "ContestFiles",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestFiles_Contests_ContestId",
                        column: x => x.ContestId,
                        principalSchema: "Laurassia",
                        principalTable: "Contests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContestStudentFiles",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContestStudentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestStudentFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestStudentFiles_ContestStudents_ContestStudentId",
                        column: x => x.ContestStudentId,
                        principalSchema: "Laurassia",
                        principalTable: "ContestStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DigitalResources_CareerId",
                schema: "TeachingManagement",
                table: "DigitalResources",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestFiles_ContestId",
                schema: "Laurassia",
                table: "ContestFiles",
                column: "ContestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestStudentFiles_ContestStudentId",
                schema: "Laurassia",
                table: "ContestStudentFiles",
                column: "ContestStudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContestStudents_Contests_ContestId",
                schema: "Laurassia",
                table: "ContestStudents",
                column: "ContestId",
                principalSchema: "Laurassia",
                principalTable: "Contests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContestStudents_Students_StudentId",
                schema: "Laurassia",
                table: "ContestStudents",
                column: "StudentId",
                principalSchema: "Generals",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DigitalResources_Careers_CareerId",
                schema: "TeachingManagement",
                table: "DigitalResources",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
