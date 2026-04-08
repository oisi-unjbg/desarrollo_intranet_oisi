using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_20032023 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MoodleId",
                schema: "Generals",
                table: "Teachers",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanUploadStudent",
                schema: "Intranet",
                table: "StudentPortfolioTypes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Disabilities",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Disabilities", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Disabilities",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropColumn(
                name: "MoodleId",
                schema: "Generals",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "CanUploadStudent",
                schema: "Intranet",
                table: "StudentPortfolioTypes");
        }
    }
}
