using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_05082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Commentary",
                schema: "Intranet",
                table: "Classes",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "VirtualClassId",
                schema: "Intranet",
                table: "Classes",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Classes_VirtualClassId",
                schema: "Intranet",
                table: "Classes",
                column: "VirtualClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_Classes_VirtualClass_VirtualClassId",
                schema: "Intranet",
                table: "Classes",
                column: "VirtualClassId",
                principalSchema: "Laurassia",
                principalTable: "VirtualClasses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classes_VirtualClass_VirtualClassId",
                schema: "Intranet",
                table: "Classes");

            migrationBuilder.DropIndex(
                name: "IX_Classes_VirtualClassId",
                schema: "Intranet",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "Commentary",
                schema: "Intranet",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "VirtualClassId",
                schema: "Intranet",
                table: "Classes");
        }
    }
}
