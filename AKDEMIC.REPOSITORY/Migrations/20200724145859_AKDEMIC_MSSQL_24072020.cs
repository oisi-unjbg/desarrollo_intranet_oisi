using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_24072020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecordHistories_InternalProcedures_InternalProcedureId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_RecordHistories_Payments_PaymentId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_PerformanceEvaluationUsers_AspNetUsers_ToUserId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropTable(
                name: "MonthlyBalances",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "LicenseQuantities",
                schema: "Scale");

            migrationBuilder.DropIndex(
                name: "IX_PerformanceEvaluationUsers_ToUserId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropIndex(
                name: "IX_RecordHistories_InternalProcedureId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropIndex(
                name: "IX_RecordHistories_PaymentId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "ToUserId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropColumn(
                name: "Dni",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "InternalProcedureId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "Name",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.AddColumn<string>(
                name: "UrlFileSession",
                schema: "Tutoring",
                table: "TutoringSessions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Commentary",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ToTeacherId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserProcedureId",
                schema: "Generals",
                table: "RecordHistories",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<int>(
                name: "DiplomaStatus",
                schema: "Degree",
                table: "RegistryPatterns",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceEvaluationUsers_ToTeacherId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                column: "ToTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_RecordHistories_UserProcedureId",
                schema: "Generals",
                table: "RecordHistories",
                column: "UserProcedureId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecordHistories_UserProcedures_UserProcedureId",
                schema: "Generals",
                table: "RecordHistories",
                column: "UserProcedureId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "UserProcedures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PerformanceEvaluationUsers_Teachers_ToTeacherId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                column: "ToTeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RecordHistories_UserProcedures_UserProcedureId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropForeignKey(
                name: "FK_PerformanceEvaluationUsers_Teachers_ToTeacherId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropIndex(
                name: "IX_PerformanceEvaluationUsers_ToTeacherId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropIndex(
                name: "IX_RecordHistories_UserProcedureId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "UrlFileSession",
                schema: "Tutoring",
                table: "TutoringSessions");

            migrationBuilder.DropColumn(
                name: "Commentary",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropColumn(
                name: "ToTeacherId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropColumn(
                name: "UserProcedureId",
                schema: "Generals",
                table: "RecordHistories");

            migrationBuilder.DropColumn(
                name: "DiplomaStatus",
                schema: "Degree",
                table: "RegistryPatterns");

            migrationBuilder.AddColumn<string>(
                name: "ToUserId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Dni",
                schema: "Generals",
                table: "RecordHistories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InternalProcedureId",
                schema: "Generals",
                table: "RecordHistories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                schema: "Generals",
                table: "RecordHistories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentId",
                schema: "Generals",
                table: "RecordHistories",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MonthlyBalances",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Year = table.Column<byte>(type: "tinyint", nullable: false),
                    Month = table.Column<byte>(type: "tinyint", nullable: false),
                    WasClosed = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MonthlyBalances", x => new { x.Year, x.Month });
                });

            migrationBuilder.CreateTable(
                name: "LicenseQuantities",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LicenseQuantities", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceEvaluationUsers_ToUserId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                column: "ToUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RecordHistories_InternalProcedureId",
                schema: "Generals",
                table: "RecordHistories",
                column: "InternalProcedureId");

            migrationBuilder.CreateIndex(
                name: "IX_RecordHistories_PaymentId",
                schema: "Generals",
                table: "RecordHistories",
                column: "PaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_RecordHistories_InternalProcedures_InternalProcedureId",
                schema: "Generals",
                table: "RecordHistories",
                column: "InternalProcedureId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "InternalProcedures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RecordHistories_Payments_PaymentId",
                schema: "Generals",
                table: "RecordHistories",
                column: "PaymentId",
                principalSchema: "EconomicManagement",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PerformanceEvaluationUsers_AspNetUsers_ToUserId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                column: "ToUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
