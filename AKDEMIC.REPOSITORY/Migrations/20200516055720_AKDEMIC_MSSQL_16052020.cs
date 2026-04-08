using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_16052020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SubInputs",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    VQuestionId = table.Column<Guid>(nullable: false),
                    Answer = table.Column<string>(maxLength: 250, nullable: false),
                    A = table.Column<decimal>(nullable: false),
                    H = table.Column<decimal>(nullable: false),
                    W = table.Column<decimal>(nullable: false),
                    X = table.Column<decimal>(nullable: false),
                    Y = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubInputs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubInputs_VQuestions_VQuestionId",
                        column: x => x.VQuestionId,
                        principalSchema: "Laurassia",
                        principalTable: "VQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SubInputs_VQuestionId",
                schema: "Laurassia",
                table: "SubInputs",
                column: "VQuestionId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubInputs",
                schema: "Laurassia");
        }
    }
}
