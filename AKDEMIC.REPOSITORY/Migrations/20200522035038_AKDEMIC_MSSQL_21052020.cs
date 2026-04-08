using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_21052020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "RelatedCourseId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsShuffle",
                schema: "Laurassia",
                table: "VExams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ShowAll",
                schema: "Laurassia",
                table: "VExams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_NonTeachingLoads_RelatedCourseId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads",
                column: "RelatedCourseId");

            migrationBuilder.AddForeignKey(
                name: "FK_NonTeachingLoads_Courses_RelatedCourseId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads",
                column: "RelatedCourseId",
                principalSchema: "Enrollment",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NonTeachingLoads_Courses_RelatedCourseId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads");

            migrationBuilder.DropIndex(
                name: "IX_NonTeachingLoads_RelatedCourseId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads");

            migrationBuilder.DropColumn(
                name: "RelatedCourseId",
                schema: "TeachingManagement",
                table: "NonTeachingLoads");

            migrationBuilder.DropColumn(
                name: "IsShuffle",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "ShowAll",
                schema: "Laurassia",
                table: "VExams");
        }
    }
}
