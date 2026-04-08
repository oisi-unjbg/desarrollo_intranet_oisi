using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_03092020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TeacherContract",
                schema: "TeachingManagement");

            migrationBuilder.DropTable(
                name: "TeacherInstructions",
                schema: "TeachingManagement");

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionalRecordCategorizationByStudents_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents",
                column: "TermId");

            migrationBuilder.AddForeignKey(
                name: "FK_InstitutionalRecordCategorizationByStudents_Terms_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InstitutionalRecordCategorizationByStudents_Terms_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents");

            migrationBuilder.DropIndex(
                name: "IX_InstitutionalRecordCategorizationByStudents_TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalRecordCategorizationByStudents");

            migrationBuilder.CreateTable(
                name: "TeacherContract",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ContractId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherContract", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherContract_Contract_ContractId",
                        column: x => x.ContractId,
                        principalTable: "Contract",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherContract_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TeacherInstructions",
                schema: "TeachingManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CountryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstituteName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LevelStudy = table.Column<int>(type: "int", nullable: false),
                    State = table.Column<bool>(type: "bit", nullable: false),
                    TeacherInformationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TimeFrame = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherInstructions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherInstructions_Countries_CountryId",
                        column: x => x.CountryId,
                        principalSchema: "Generals",
                        principalTable: "Countries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherInstructions_TeacherInformations_TeacherInformationId",
                        column: x => x.TeacherInformationId,
                        principalSchema: "TeachingManagement",
                        principalTable: "TeacherInformations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TeacherContract_ContractId",
                schema: "TeachingManagement",
                table: "TeacherContract",
                column: "ContractId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherContract_TeacherId",
                schema: "TeachingManagement",
                table: "TeacherContract",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherInstructions_CountryId",
                schema: "TeachingManagement",
                table: "TeacherInstructions",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherInstructions_TeacherInformationId",
                schema: "TeachingManagement",
                table: "TeacherInstructions",
                column: "TeacherInformationId");
        }
    }
}
