using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_12082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExamClassrooms_AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.AddColumn<Guid>(
                name: "ConceptId",
                schema: "Admission",
                table: "Prospects",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AdmissionExamId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "UserProcedureFiles",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserProcedureId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    Path = table.Column<string>(nullable: true),
                    Size = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProcedureFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserProcedureFiles_UserProcedures_UserProcedureId",
                        column: x => x.UserProcedureId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "UserProcedures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionExamClassroomTeachers_AdmissionExamId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "AdmissionExamId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProcedureFiles_UserProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureFiles",
                column: "UserProcedureId");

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
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExams_AdmissionExamId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "AdmissionExamId",
                principalSchema: "Admission",
                principalTable: "AdmissionExams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExamClassrooms_AdmissionExamClassroomId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AdmissionExams_AdmissionExamId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropTable(
                name: "UserProcedureFiles",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionExamClassroomTeachers_AdmissionExamId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropColumn(
                name: "ConceptId",
                schema: "Admission",
                table: "Prospects");

            migrationBuilder.DropColumn(
                name: "AdmissionExamId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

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
    }
}
