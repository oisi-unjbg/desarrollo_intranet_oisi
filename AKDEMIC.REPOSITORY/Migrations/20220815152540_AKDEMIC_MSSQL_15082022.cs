using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_15082022 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PreuniversitaryGroups_Teachers_TeacherId",
                schema: "Preuniversitary",
                table: "PreuniversitaryGroups");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Tutoring",
                table: "TutoringPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Tutoring",
                table: "TutoringPlans",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Tutoring",
                table: "TutoringPlans",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Tutoring",
                table: "TutoringPlans",
                nullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ResolutionCategoryId",
                schema: "ResolutiveAct",
                table: "Documents",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "ResolutiveAct",
                table: "Documents",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<decimal>(
                name: "TeacherExamScore",
                schema: "Intranet",
                table: "SubstituteExams",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CampusId",
                schema: "Intranet",
                table: "AcademicSummaries",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HtmlContent",
                schema: "Generals",
                table: "RecordHistories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Correlative",
                schema: "DocumentaryProcedure",
                table: "UserProcedures",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Admission",
                table: "PostulantAdmissionRequirements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Admission",
                table: "PostulantAdmissionRequirements",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsValidated",
                schema: "Admission",
                table: "PostulantAdmissionRequirements",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Admission",
                table: "PostulantAdmissionRequirements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Admission",
                table: "PostulantAdmissionRequirements",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ValidationDate",
                schema: "Admission",
                table: "PostulantAdmissionRequirements",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPostgraduateFormat",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "TutoringPlanHistories",
                schema: "Tutoring",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    TutoringPlanId = table.Column<Guid>(nullable: false),
                    Url = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TutoringPlanHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TutoringPlanHistories_TutoringPlans_TutoringPlanId",
                        column: x => x.TutoringPlanId,
                        principalSchema: "Tutoring",
                        principalTable: "TutoringPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentUserProcedures_CourseId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_TutoringPlanHistories_TutoringPlanId",
                schema: "Tutoring",
                table: "TutoringPlanHistories",
                column: "TutoringPlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentUserProcedures_Courses_CourseId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures",
                column: "CourseId",
                principalSchema: "Enrollment",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PreuniversitaryGroups_AspNetUsers_TeacherId",
                schema: "Preuniversitary",
                table: "PreuniversitaryGroups",
                column: "TeacherId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentUserProcedures_Courses_CourseId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures");

            migrationBuilder.DropForeignKey(
                name: "FK_PreuniversitaryGroups_AspNetUsers_TeacherId",
                schema: "Preuniversitary",
                table: "PreuniversitaryGroups");

            migrationBuilder.DropTable(
                name: "TutoringPlanHistories",
                schema: "Tutoring");

            migrationBuilder.DropIndex(
                name: "IX_StudentUserProcedures_CourseId",
                schema: "DocumentaryProcedure",
                table: "StudentUserProcedures");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Tutoring",
                table: "TutoringPlans");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Tutoring",
                table: "TutoringPlans");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Tutoring",
                table: "TutoringPlans");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Tutoring",
                table: "TutoringPlans");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "ResolutiveAct",
                table: "Documents");

            migrationBuilder.DropColumn(
                name: "TeacherExamScore",
                schema: "Intranet",
                table: "SubstituteExams");

            migrationBuilder.DropColumn(
                name: "CampusId",
                schema: "Intranet",
                table: "AcademicSummaries");

            migrationBuilder.DropColumn(
                name: "HtmlContent",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "Correlative",
                schema: "DocumentaryProcedure",
                table: "UserProcedures");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Admission",
                table: "PostulantAdmissionRequirements");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Admission",
                table: "PostulantAdmissionRequirements");

            migrationBuilder.DropColumn(
                name: "IsValidated",
                schema: "Admission",
                table: "PostulantAdmissionRequirements");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Admission",
                table: "PostulantAdmissionRequirements");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Admission",
                table: "PostulantAdmissionRequirements");

            migrationBuilder.DropColumn(
                name: "ValidationDate",
                schema: "Admission",
                table: "PostulantAdmissionRequirements");

            migrationBuilder.DropColumn(
                name: "IsPostgraduateFormat",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.AlterColumn<Guid>(
                name: "ResolutionCategoryId",
                schema: "ResolutiveAct",
                table: "Documents",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PreuniversitaryGroups_Teachers_TeacherId",
                schema: "Preuniversitary",
                table: "PreuniversitaryGroups",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
