using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_12082020_3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExamClassrooms_AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionExamClassroomTeachers_AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropColumn(
                name: "AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.AddColumn<Guid>(
                name: "AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionExamClassroomTeachers_AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "AdmissionExamClassroomId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExamClassrooms_AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "AdmissionExamClassroomId",
                principalSchema: "Admission",
                principalTable: "AdmissionExamClassrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExamClassrooms_AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionExamClassroomTeachers_AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropColumn(
                name: "AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.AddColumn<Guid>(
                name: "AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionExamClassroomTeachers_AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "AdmissionExamClassroomId1");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExamClassrooms_AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "AdmissionExamClassroomId1",
                principalSchema: "Admission",
                principalTable: "AdmissionExamClassrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
