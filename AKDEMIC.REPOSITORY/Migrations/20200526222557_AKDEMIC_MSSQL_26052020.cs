using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_26052020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CurrentAccountId",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CourseSyllabusTeachers",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CourseSyllabusId = table.Column<Guid>(nullable: false),
                    TeacherId = table.Column<string>(nullable: true),
                    TempTeacherName = table.Column<string>(nullable: true),
                    Condition = table.Column<string>(nullable: true),
                    Speciality = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CourseSyllabusTeachers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CourseSyllabusTeachers_CourseSyllabus_CourseSyllabusId",
                        column: x => x.CourseSyllabusId,
                        principalSchema: "Enrollment",
                        principalTable: "CourseSyllabus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CourseSyllabusTeachers_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_CurrentAccountId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "CurrentAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSyllabusTeachers_CourseSyllabusId",
                schema: "Enrollment",
                table: "CourseSyllabusTeachers",
                column: "CourseSyllabusId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseSyllabusTeachers_TeacherId",
                schema: "Enrollment",
                table: "CourseSyllabusTeachers",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_CurrentAccounts_CurrentAccountId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "CurrentAccountId",
                principalSchema: "EconomicManagement",
                principalTable: "CurrentAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_CurrentAccounts_CurrentAccountId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropTable(
                name: "CourseSyllabusTeachers",
                schema: "Enrollment");

            migrationBuilder.DropIndex(
                name: "IX_Payments_CurrentAccountId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "CurrentAccountId",
                schema: "EconomicManagement",
                table: "Payments");
        }
    }
}
