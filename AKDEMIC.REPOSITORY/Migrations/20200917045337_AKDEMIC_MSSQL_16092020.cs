using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_16092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QualificationLogs",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    DateTime = table.Column<DateTime>(nullable: false),
                    VExamDetailId = table.Column<Guid>(nullable: false),
                    Value = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualificationLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualificationLogs_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QualificationLogs_VExamDetails_VExamDetailId",
                        column: x => x.VExamDetailId,
                        principalSchema: "Laurassia",
                        principalTable: "VExamDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QualificationLogs_UserId",
                schema: "Laurassia",
                table: "QualificationLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_QualificationLogs_VExamDetailId",
                schema: "Laurassia",
                table: "QualificationLogs",
                column: "VExamDetailId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QualificationLogs",
                schema: "Laurassia");
        }
    }
}
