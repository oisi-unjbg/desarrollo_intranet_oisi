using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_23062020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CareerId",
                schema: "Scale",
                table: "AcademicDepartments",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsBankPayment",
                schema: "EconomicManagement",
                table: "Incomes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "BankTemporalPayments",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CurrentAccount = table.Column<string>(nullable: true),
                    ConceptId = table.Column<Guid>(nullable: false),
                    CurrentId = table.Column<Guid>(nullable: false),
                    ClientId = table.Column<Guid>(nullable: true),
                    Code = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    UserCode = table.Column<string>(nullable: true),
                    User = table.Column<string>(nullable: true),
                    Type = table.Column<string>(nullable: true),
                    Amount = table.Column<decimal>(nullable: false),
                    Date = table.Column<string>(nullable: true),
                    Time = table.Column<string>(nullable: true),
                    SecuenceCode = table.Column<string>(nullable: true),
                    BankCashierCode = table.Column<string>(nullable: true),
                    BankAgentCode = table.Column<string>(nullable: true),
                    BankCondition = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BankTemporalPayments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupervisorCareers",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    CareerId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupervisorCareers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupervisorCareers_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupervisorCareers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicDepartments_CareerId",
                schema: "Scale",
                table: "AcademicDepartments",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorCareers_CareerId",
                schema: "Laurassia",
                table: "SupervisorCareers",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_SupervisorCareers_UserId",
                schema: "Laurassia",
                table: "SupervisorCareers",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicDepartments_Careers_CareerId",
                schema: "Scale",
                table: "AcademicDepartments",
                column: "CareerId",
                principalSchema: "Generals",
                principalTable: "Careers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicDepartments_Careers_CareerId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropTable(
                name: "BankTemporalPayments",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "SupervisorCareers",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_AcademicDepartments_CareerId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropColumn(
                name: "CareerId",
                schema: "Scale",
                table: "AcademicDepartments");

            migrationBuilder.DropColumn(
                name: "IsBankPayment",
                schema: "EconomicManagement",
                table: "Incomes");
        }
    }
}
