using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_07072020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_OtherQualificationStudents_StudentSectionId",
                table: "OtherQualificationStudents",
                column: "StudentSectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_OtherQualificationStudents_StudentSections_StudentSectionId",
                table: "OtherQualificationStudents",
                column: "StudentSectionId",
                principalSchema: "Enrollment",
                principalTable: "StudentSections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OtherQualificationStudents_StudentSections_StudentSectionId",
                table: "OtherQualificationStudents");

            migrationBuilder.DropIndex(
                name: "IX_OtherQualificationStudents_StudentSectionId",
                table: "OtherQualificationStudents");
        }
    }
}
