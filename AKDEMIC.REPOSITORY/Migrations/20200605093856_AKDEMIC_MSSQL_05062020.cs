using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_05062020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VirtualClass_VirtualClassDetails_VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropIndex(
                name: "IX_VirtualClass_VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropColumn(
                name: "VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.AddColumn<Guid>(
                name: "VirtualClassCredentialId",
                schema: "Laurassia",
                table: "VirtualClasses",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "CourseUnits",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250);

            migrationBuilder.CreateTable(
                name: "VirtualClassCredentials",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TeacherId = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true),
                    Site = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VirtualClassCredentials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VirtualClassCredentials_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VirtualClass_VirtualClassCredentialId",
                schema: "Laurassia",
                table: "VirtualClasses",
                column: "VirtualClassCredentialId");

            migrationBuilder.CreateIndex(
                name: "IX_VirtualClassCredentials_TeacherId",
                schema: "Laurassia",
                table: "VirtualClassCredentials",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_VirtualClass_VirtualClassCredentials_VirtualClassCredentialId",
                schema: "Laurassia",
                table: "VirtualClasses",
                column: "VirtualClassCredentialId",
                principalSchema: "Laurassia",
                principalTable: "VirtualClassCredentials",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VirtualClass_VirtualClassCredentials_VirtualClassCredentialId",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropTable(
                name: "VirtualClassCredentials",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_VirtualClass_VirtualClassCredentialId",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropColumn(
                name: "VirtualClassCredentialId",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.AddColumn<Guid>(
                name: "VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClasses",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "CourseUnits",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string));

            migrationBuilder.CreateIndex(
                name: "IX_VirtualClass_VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClasses",
                column: "VirtualClassDetailId");

            migrationBuilder.AddForeignKey(
                name: "FK_VirtualClass_VirtualClassDetails_VirtualClassDetailId",
                schema: "Laurassia",
                table: "VirtualClasses",
                column: "VirtualClassDetailId",
                principalSchema: "Laurassia",
                principalTable: "VirtualClassDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
