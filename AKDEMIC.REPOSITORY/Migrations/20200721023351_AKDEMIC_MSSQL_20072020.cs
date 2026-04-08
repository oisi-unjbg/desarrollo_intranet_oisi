using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_20072020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "Month",
                schema: "EconomicManagement",
                table: "Expenses",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "MonthlyBalances",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Month = table.Column<byte>(nullable: false),
                    Year = table.Column<byte>(nullable: false),
                    WasClosed = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonthlyBalances", x => new { x.Year, x.Month });
                });

            migrationBuilder.CreateTable(
                name: "CareerAccreditations",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    ResolutionFile = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false),
                    CareerId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareerAccreditations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CareerAccreditations_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CareerAccreditations_CareerId",
                schema: "Generals",
                table: "CareerAccreditations",
                column: "CareerId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MonthlyBalances",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "CareerAccreditations",
                schema: "Generals");

            migrationBuilder.DropColumn(
                name: "Month",
                schema: "EconomicManagement",
                table: "Expenses");
        }
    }
}
