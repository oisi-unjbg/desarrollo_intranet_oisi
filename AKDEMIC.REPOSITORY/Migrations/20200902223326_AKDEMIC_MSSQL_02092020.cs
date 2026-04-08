using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_02092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentFamilies_Districts_DistrictId",
                schema: "Intranet",
                table: "StudentFamilies");

            migrationBuilder.DropIndex(
                name: "IX_StudentFamilies_DistrictId",
                schema: "Intranet",
                table: "StudentFamilies");

            migrationBuilder.DropColumn(
                name: "DistrictId",
                schema: "Intranet",
                table: "StudentFamilies");

            migrationBuilder.AddColumn<int>(
                name: "EntityCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EntityCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EntityCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "EntityCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.AddColumn<Guid>(
                name: "DistrictId",
                schema: "Intranet",
                table: "StudentFamilies",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_StudentFamilies_DistrictId",
                schema: "Intranet",
                table: "StudentFamilies",
                column: "DistrictId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentFamilies_Districts_DistrictId",
                schema: "Intranet",
                table: "StudentFamilies",
                column: "DistrictId",
                principalSchema: "Generals",
                principalTable: "Districts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
