using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_18042022 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Campus");

            migrationBuilder.CreateTable(
                name: "GeneralLinks",
                schema: "Campus",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Link = table.Column<string>(nullable: true),
                    ImageUrl = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralLinks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GeneralLinkRoles",
                schema: "Campus",
                columns: table => new
                {
                    ApplicationRoleId = table.Column<string>(nullable: false),
                    GeneralLinkId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralLinkRoles", x => new { x.GeneralLinkId, x.ApplicationRoleId });
                    table.ForeignKey(
                        name: "FK_GeneralLinkRoles_AspNetRoles_ApplicationRoleId",
                        column: x => x.ApplicationRoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GeneralLinkRoles_GeneralLinks_GeneralLinkId",
                        column: x => x.GeneralLinkId,
                        principalSchema: "Campus",
                        principalTable: "GeneralLinks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GeneralLinkRoles_ApplicationRoleId",
                schema: "Campus",
                table: "GeneralLinkRoles",
                column: "ApplicationRoleId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GeneralLinkRoles",
                schema: "Campus");

            migrationBuilder.DropTable(
                name: "GeneralLinks",
                schema: "Campus");
        }
    }
}
