using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_16032021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "OtherQualificationStudents",
                newName: "OtherQualificationStudents",
                newSchema: "Laurassia");

            migrationBuilder.RenameTable(
                name: "OtherQualifications",
                newName: "OtherQualifications",
                newSchema: "Laurassia");

            migrationBuilder.RenameTable(
                name: "FrequentQuestionLinks",
                newName: "FrequentQuestionLinks",
                newSchema: "Laurassia");

            migrationBuilder.AddColumn<bool>(
                name: "IsAfroperuvian",
                schema: "Admission",
                table: "Postulants",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsAsianDescendant",
                schema: "Admission",
                table: "Postulants",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "OriginalPeople",
                schema: "Admission",
                table: "Postulants",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PostulantOriginalLanguages",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    PostulantId = table.Column<Guid>(nullable: false),
                    Language = table.Column<int>(nullable: false),
                    Level = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostulantOriginalLanguages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PostulantOriginalLanguages_Postulants_PostulantId",
                        column: x => x.PostulantId,
                        principalSchema: "Admission",
                        principalTable: "Postulants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PostulantOriginalLanguages_PostulantId",
                schema: "Admission",
                table: "PostulantOriginalLanguages",
                column: "PostulantId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PostulantOriginalLanguages",
                schema: "Admission");

            migrationBuilder.DropColumn(
                name: "IsAfroperuvian",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "IsAsianDescendant",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.DropColumn(
                name: "OriginalPeople",
                schema: "Admission",
                table: "Postulants");

            migrationBuilder.RenameTable(
                name: "OtherQualificationStudents",
                schema: "Laurassia",
                newName: "OtherQualificationStudents");

            migrationBuilder.RenameTable(
                name: "OtherQualifications",
                schema: "Laurassia",
                newName: "OtherQualifications");

            migrationBuilder.RenameTable(
                name: "FrequentQuestionLinks",
                schema: "Laurassia",
                newName: "FrequentQuestionLinks");
        }
    }
}
