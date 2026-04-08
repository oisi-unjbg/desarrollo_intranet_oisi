using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_16022023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "JobExchange",
                table: "InternshipRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PasswordChangeDate",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "FavoriteCompanies",
                schema: "JobExchange",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteCompanies", x => new { x.UserId, x.CompanyId });
                    table.ForeignKey(
                        name: "FK_FavoriteCompanies_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FavoriteCompanies_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalSchema: "JobExchange",
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IndicatorProcesses",
                schema: "Indicators",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicatorProcesses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreuniversitaryExams",
                schema: "Preuniversitary",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MinimumScore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Weight = table.Column<int>(type: "int", nullable: false),
                    DateEvaluation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PreuniversitaryTermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreuniversitaryExams", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreuniversitaryExams_PreuniversitaryTerms_PreuniversitaryTermId",
                        column: x => x.PreuniversitaryTermId,
                        principalSchema: "Preuniversitary",
                        principalTable: "PreuniversitaryTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IndicatorImprovements",
                schema: "Indicators",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Number = table.Column<int>(type: "int", nullable: false),
                    IndicatorProcessesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IndicatorImprovements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IndicatorImprovements_IndicatorProcesses_IndicatorProcessesId",
                        column: x => x.IndicatorProcessesId,
                        principalSchema: "Indicators",
                        principalTable: "IndicatorProcesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PreuniversitaryExamClassrooms",
                schema: "Preuniversitary",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassroomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Vacancies = table.Column<int>(type: "int", nullable: false),
                    PreuniversitaryExamId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreuniversitaryExamClassrooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreuniversitaryExamClassrooms_Classrooms_ClassroomId",
                        column: x => x.ClassroomId,
                        principalSchema: "Enrollment",
                        principalTable: "Classrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreuniversitaryExamClassrooms_PreuniversitaryExams_PreuniversitaryExamId",
                        column: x => x.PreuniversitaryExamId,
                        principalSchema: "Preuniversitary",
                        principalTable: "PreuniversitaryExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PreuniversitaryExamClassroomPostulants",
                schema: "Preuniversitary",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreuniversitaryPostulantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreuniversitaryExamClassroomId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Attended = table.Column<bool>(type: "bit", nullable: false),
                    Seat = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreuniversitaryExamClassroomPostulants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreuniversitaryExamClassroomPostulants_PreuniversitaryExamClassrooms_PreuniversitaryExamClassroomId",
                        column: x => x.PreuniversitaryExamClassroomId,
                        principalSchema: "Preuniversitary",
                        principalTable: "PreuniversitaryExamClassrooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PreuniversitaryExamClassroomPostulants_PreuniversitaryPostulants_PreuniversitaryPostulantId",
                        column: x => x.PreuniversitaryPostulantId,
                        principalSchema: "Preuniversitary",
                        principalTable: "PreuniversitaryPostulants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PreuniversitaryExamTeachers",
                schema: "Preuniversitary",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreuniversitaryExamId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreuniversitaryExamClassroomId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreuniversitaryExamTeachers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreuniversitaryExamTeachers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PreuniversitaryExamTeachers_PreuniversitaryExamClassrooms_PreuniversitaryExamClassroomId",
                        column: x => x.PreuniversitaryExamClassroomId,
                        principalSchema: "Preuniversitary",
                        principalTable: "PreuniversitaryExamClassrooms",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PreuniversitaryExamTeachers_PreuniversitaryExams_PreuniversitaryExamId",
                        column: x => x.PreuniversitaryExamId,
                        principalSchema: "Preuniversitary",
                        principalTable: "PreuniversitaryExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteCompanies_CompanyId",
                schema: "JobExchange",
                table: "FavoriteCompanies",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_IndicatorImprovements_IndicatorProcessesId",
                schema: "Indicators",
                table: "IndicatorImprovements",
                column: "IndicatorProcessesId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryExamClassroomPostulants_PreuniversitaryExamClassroomId",
                schema: "Preuniversitary",
                table: "PreuniversitaryExamClassroomPostulants",
                column: "PreuniversitaryExamClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryExamClassroomPostulants_PreuniversitaryPostulantId",
                schema: "Preuniversitary",
                table: "PreuniversitaryExamClassroomPostulants",
                column: "PreuniversitaryPostulantId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryExamClassrooms_ClassroomId",
                schema: "Preuniversitary",
                table: "PreuniversitaryExamClassrooms",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryExamClassrooms_PreuniversitaryExamId",
                schema: "Preuniversitary",
                table: "PreuniversitaryExamClassrooms",
                column: "PreuniversitaryExamId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryExams_PreuniversitaryTermId",
                schema: "Preuniversitary",
                table: "PreuniversitaryExams",
                column: "PreuniversitaryTermId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryExamTeachers_PreuniversitaryExamClassroomId",
                schema: "Preuniversitary",
                table: "PreuniversitaryExamTeachers",
                column: "PreuniversitaryExamClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryExamTeachers_PreuniversitaryExamId",
                schema: "Preuniversitary",
                table: "PreuniversitaryExamTeachers",
                column: "PreuniversitaryExamId");

            migrationBuilder.CreateIndex(
                name: "IX_PreuniversitaryExamTeachers_UserId",
                schema: "Preuniversitary",
                table: "PreuniversitaryExamTeachers",
                column: "UserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FavoriteCompanies",
                schema: "JobExchange");

            migrationBuilder.DropTable(
                name: "IndicatorImprovements",
                schema: "Indicators");

            migrationBuilder.DropTable(
                name: "PreuniversitaryExamClassroomPostulants",
                schema: "Preuniversitary");

            migrationBuilder.DropTable(
                name: "PreuniversitaryExamTeachers",
                schema: "Preuniversitary");

            migrationBuilder.DropTable(
                name: "IndicatorProcesses",
                schema: "Indicators");

            migrationBuilder.DropTable(
                name: "PreuniversitaryExamClassrooms",
                schema: "Preuniversitary");

            migrationBuilder.DropTable(
                name: "PreuniversitaryExams",
                schema: "Preuniversitary");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "JobExchange",
                table: "InternshipRequests");

            migrationBuilder.DropColumn(
                name: "Code",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures");

            migrationBuilder.DropColumn(
                name: "PasswordChangeDate",
                table: "AspNetUsers");
        }
    }
}
