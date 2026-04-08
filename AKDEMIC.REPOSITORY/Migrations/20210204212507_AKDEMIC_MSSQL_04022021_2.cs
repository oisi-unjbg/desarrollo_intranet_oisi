using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_04022021_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Contests",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Requirements = table.Column<string>(nullable: true),
                    InscriptionStart = table.Column<DateTime>(nullable: false),
                    InscriptionEnd = table.Column<DateTime>(nullable: false),
                    SelectionStart = table.Column<DateTime>(nullable: false),
                    SelecctionEnd = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContestFiles",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ContestId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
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
                name: "ContestStudents",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Approbed = table.Column<bool>(nullable: true),
                    ApprobedDatetime = table.Column<DateTime>(nullable: true),
                    Commentary = table.Column<string>(nullable: true),
                    Place = table.Column<int>(nullable: true),
                    StudentId = table.Column<Guid>(nullable: false),
                    ContestId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestStudents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContestStudents_Contests_ContestId",
                        column: x => x.ContestId,
                        principalSchema: "Laurassia",
                        principalTable: "Contests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContestStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContestStudentFiles",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ContestStudentId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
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
                name: "IX_ContestFiles_ContestId",
                schema: "Laurassia",
                table: "ContestFiles",
                column: "ContestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestStudentFiles_ContestStudentId",
                schema: "Laurassia",
                table: "ContestStudentFiles",
                column: "ContestStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestStudents_ContestId",
                schema: "Laurassia",
                table: "ContestStudents",
                column: "ContestId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestStudents_StudentId",
                schema: "Laurassia",
                table: "ContestStudents",
                column: "StudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContestFiles",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "ContestStudentFiles",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "ContestStudents",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "Contests",
                schema: "Laurassia");
        }
    }
}
