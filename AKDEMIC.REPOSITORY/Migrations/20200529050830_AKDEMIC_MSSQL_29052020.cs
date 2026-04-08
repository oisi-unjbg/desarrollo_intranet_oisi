using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_29052020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeSpan>(
                name: "TimeElapsed",
                schema: "Laurassia",
                table: "VExamStudents",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AddColumn<DateTime>(
                name: "LastUpdate",
                schema: "Laurassia",
                table: "VExamDetails",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<byte>(
                name: "Modality",
                schema: "Enrollment",
                table: "CourseTerms",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<string>(
                name: "BankCode",
                schema: "EconomicManagement",
                table: "Concepts",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LoginDetails",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DateStart = table.Column<DateTime>(nullable: false),
                    DateEnd = table.Column<DateTime>(nullable: true),
                    LoginId = table.Column<string>(nullable: true),
                    Connection = table.Column<string>(nullable: true),
                    Segment = table.Column<string>(nullable: true),
                    Sectionid = table.Column<Guid>(nullable: true),
                    UserId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoginDetails_Logins_LoginId",
                        column: x => x.LoginId,
                        principalSchema: "Laurassia",
                        principalTable: "Logins",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LoginDetails_LoginId",
                schema: "Laurassia",
                table: "LoginDetails",
                column: "LoginId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoginDetails",
                schema: "Laurassia");

            migrationBuilder.DropColumn(
                name: "TimeElapsed",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "LastUpdate",
                schema: "Laurassia",
                table: "VExamDetails");

            migrationBuilder.DropColumn(
                name: "Modality",
                schema: "Enrollment",
                table: "CourseTerms");

            migrationBuilder.DropColumn(
                name: "BankCode",
                schema: "EconomicManagement",
                table: "Concepts");
        }
    }
}
