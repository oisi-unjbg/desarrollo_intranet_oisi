using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_12082020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExamClassrooms_AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_Teachers_TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AdmissionExamClassroomTeachers",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropColumn(
                name: "AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AdmissionExamClassroomTeachers",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "Id");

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

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_Teachers_TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExamClassrooms_AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_Teachers_TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AdmissionExamClassroomTeachers",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionExamClassroomTeachers_AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropColumn(
                name: "AdmissionExamClassroomId1",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.AlterColumn<string>(
                name: "TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_AdmissionExamClassroomTeachers",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                columns: new[] { "AdmissionExamClassroomId", "TeacherId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExamClassrooms_AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "AdmissionExamClassroomId",
                principalSchema: "Admission",
                principalTable: "AdmissionExamClassrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_Teachers_TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
