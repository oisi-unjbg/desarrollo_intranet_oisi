using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_10082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherSections_SectionGroups_SectionGroupId",
                schema: "Enrollment",
                table: "TeacherSections");

            migrationBuilder.DropIndex(
                name: "IX_TeacherSections_SectionGroupId",
                schema: "Enrollment",
                table: "TeacherSections");

            migrationBuilder.DropColumn(
                name: "SectionGroupId",
                schema: "Enrollment",
                table: "TeacherSections");

            migrationBuilder.AddColumn<Guid>(
                name: "SectionGroupId",
                schema: "Intranet",
                table: "ClassSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Abbreviation",
                schema: "CategorizationLevelHeader",
                table: "CategorizationLevelHeaders",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClassSchedules_SectionGroupId",
                schema: "Intranet",
                table: "ClassSchedules",
                column: "SectionGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassSchedules_SectionGroups_SectionGroupId",
                schema: "Intranet",
                table: "ClassSchedules",
                column: "SectionGroupId",
                principalSchema: "Enrollment",
                principalTable: "SectionGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassSchedules_SectionGroups_SectionGroupId",
                schema: "Intranet",
                table: "ClassSchedules");

            migrationBuilder.DropIndex(
                name: "IX_ClassSchedules_SectionGroupId",
                schema: "Intranet",
                table: "ClassSchedules");

            migrationBuilder.DropColumn(
                name: "SectionGroupId",
                schema: "Intranet",
                table: "ClassSchedules");

            migrationBuilder.DropColumn(
                name: "Abbreviation",
                schema: "CategorizationLevelHeader",
                table: "CategorizationLevelHeaders");

            migrationBuilder.AddColumn<Guid>(
                name: "SectionGroupId",
                schema: "Enrollment",
                table: "TeacherSections",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSections_SectionGroupId",
                schema: "Enrollment",
                table: "TeacherSections",
                column: "SectionGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherSections_SectionGroups_SectionGroupId",
                schema: "Enrollment",
                table: "TeacherSections",
                column: "SectionGroupId",
                principalSchema: "Enrollment",
                principalTable: "SectionGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
