using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_28082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "WorkerLaborRegimeId",
                schema: "TeachingManagement",
                table: "TeacherDedication",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkerLaborRegimeId",
                schema: "Scale",
                table: "WorkerLaborConditions",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EvaluationId",
                schema: "Intranet",
                table: "Classes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Score",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareAnswerByStudents",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Classes_EvaluationId",
                schema: "Intranet",
                table: "Classes",
                column: "EvaluationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Classes_Evaluations_EvaluationId",
                schema: "Intranet",
                table: "Classes",
                column: "EvaluationId",
                principalSchema: "Enrollment",
                principalTable: "Evaluations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Classes_Evaluations_EvaluationId",
                schema: "Intranet",
                table: "Classes");

            migrationBuilder.DropIndex(
                name: "IX_Classes_EvaluationId",
                schema: "Intranet",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "EvaluationId",
                schema: "Intranet",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "Score",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareAnswerByStudents");

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkerLaborRegimeId",
                schema: "TeachingManagement",
                table: "TeacherDedication",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<Guid>(
                name: "WorkerLaborRegimeId",
                schema: "Scale",
                table: "WorkerLaborConditions",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));
        }
    }
}
