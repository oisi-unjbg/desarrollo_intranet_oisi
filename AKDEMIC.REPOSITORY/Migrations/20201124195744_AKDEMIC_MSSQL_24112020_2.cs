using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_24112020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "RubricType",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.CreateTable(
                name: "HomeworkFiles",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    HomeworkId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeworkFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HomeworkFiles_Homework_HomeworkId",
                        column: x => x.HomeworkId,
                        principalSchema: "Laurassia",
                        principalTable: "Homeworks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HomeworkStudentFiles",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    HomeworkStudentId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true),
                    Date = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeworkStudentFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HomeworkStudentFiles_HomeworkStudent_HomeworkStudentId",
                        column: x => x.HomeworkStudentId,
                        principalSchema: "Laurassia",
                        principalTable: "HomeworkStudents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HomeworkFiles_HomeworkId",
                schema: "Laurassia",
                table: "HomeworkFiles",
                column: "HomeworkId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeworkStudentFiles_HomeworkStudentId",
                schema: "Laurassia",
                table: "HomeworkStudentFiles",
                column: "HomeworkStudentId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HomeworkFiles",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "HomeworkStudentFiles",
                schema: "Laurassia");

            migrationBuilder.DropColumn(
                name: "RubricType",
                schema: "Laurassia",
                table: "Homeworks");
        }
    }
}
