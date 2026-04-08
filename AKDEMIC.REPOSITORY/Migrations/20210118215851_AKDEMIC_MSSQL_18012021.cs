using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_18012021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GradeRectifications_AcademicHistories_AcademicHistoryId",
                schema: "Intranet",
                table: "GradeRectifications");

            migrationBuilder.DropIndex(
                name: "IX_GradeRectifications_AcademicHistoryId",
                schema: "Intranet",
                table: "GradeRectifications");

            migrationBuilder.DropColumn(
                name: "AcademicHistoryId",
                schema: "Intranet",
                table: "GradeRectifications");

            migrationBuilder.AddColumn<Guid>(
                name: "PerformanceEvaluationId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Credits",
                schema: "Scale",
                table: "WorkerTrainings",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Credits",
                schema: "Scale",
                table: "WorkerDiplomates",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Observation",
                schema: "Intranet",
                table: "StudentObservations",
                maxLength: 3000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonFile",
                schema: "Intranet",
                table: "GradeRectifications",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateAsignOrder",
                schema: "EconomicManagement",
                table: "UserRequirements",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ReceivedOrders",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    QuantityReceived = table.Column<int>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    UserRequirementId = table.Column<Guid>(nullable: false),
                    OrderId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceivedOrders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceivedOrders_Orders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceivedOrders_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceivedOrders_UserRequirements_UserRequirementId",
                        column: x => x.UserRequirementId,
                        principalSchema: "EconomicManagement",
                        principalTable: "UserRequirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RelatedPerformanceEvaluationTemplates",
                schema: "TeachingManagement",
                columns: table => new
                {
                    PerformanceEvaluationTemplateId = table.Column<Guid>(nullable: false),
                    PerformanceEvaluationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelatedPerformanceEvaluationTemplates", x => new { x.PerformanceEvaluationTemplateId, x.PerformanceEvaluationId });
                    table.ForeignKey(
                        name: "FK_RelatedPerformanceEvaluationTemplates_PerformanceEvaluations_PerformanceEvaluationId",
                        column: x => x.PerformanceEvaluationId,
                        principalSchema: "TeachingManagement",
                        principalTable: "PerformanceEvaluations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RelatedPerformanceEvaluationTemplates_PerformanceEvaluationTemplates_PerformanceEvaluationTemplateId",
                        column: x => x.PerformanceEvaluationTemplateId,
                        principalSchema: "TeachingManagement",
                        principalTable: "PerformanceEvaluationTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PerformanceEvaluationUsers_PerformanceEvaluationId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                column: "PerformanceEvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivedOrders_OrderId",
                schema: "EconomicManagement",
                table: "ReceivedOrders",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivedOrders_UserId",
                schema: "EconomicManagement",
                table: "ReceivedOrders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivedOrders_UserRequirementId",
                schema: "EconomicManagement",
                table: "ReceivedOrders",
                column: "UserRequirementId");

            migrationBuilder.CreateIndex(
                name: "IX_RelatedPerformanceEvaluationTemplates_PerformanceEvaluationId",
                schema: "TeachingManagement",
                table: "RelatedPerformanceEvaluationTemplates",
                column: "PerformanceEvaluationId");

            migrationBuilder.AddForeignKey(
                name: "FK_PerformanceEvaluationUsers_PerformanceEvaluations_PerformanceEvaluationId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers",
                column: "PerformanceEvaluationId",
                principalSchema: "TeachingManagement",
                principalTable: "PerformanceEvaluations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PerformanceEvaluationUsers_PerformanceEvaluations_PerformanceEvaluationId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropTable(
                name: "ReceivedOrders",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "RelatedPerformanceEvaluationTemplates",
                schema: "TeachingManagement");

            migrationBuilder.DropIndex(
                name: "IX_PerformanceEvaluationUsers_PerformanceEvaluationId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropColumn(
                name: "PerformanceEvaluationId",
                schema: "TeachingManagement",
                table: "PerformanceEvaluationUsers");

            migrationBuilder.DropColumn(
                name: "Credits",
                schema: "Scale",
                table: "WorkerTrainings");

            migrationBuilder.DropColumn(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties");

            migrationBuilder.DropColumn(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties");

            migrationBuilder.DropColumn(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropColumn(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropColumn(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropColumn(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropColumn(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropColumn(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropColumn(
                name: "Credits",
                schema: "Scale",
                table: "WorkerDiplomates");

            migrationBuilder.DropColumn(
                name: "BookNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropColumn(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropColumn(
                name: "ReasonFile",
                schema: "Intranet",
                table: "GradeRectifications");

            migrationBuilder.DropColumn(
                name: "UpdateAsignOrder",
                schema: "EconomicManagement",
                table: "UserRequirements");

            migrationBuilder.AlterColumn<string>(
                name: "Observation",
                schema: "Intranet",
                table: "StudentObservations",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 3000,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AcademicHistoryId",
                schema: "Intranet",
                table: "GradeRectifications",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_GradeRectifications_AcademicHistoryId",
                schema: "Intranet",
                table: "GradeRectifications",
                column: "AcademicHistoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_GradeRectifications_AcademicHistories_AcademicHistoryId",
                schema: "Intranet",
                table: "GradeRectifications",
                column: "AcademicHistoryId",
                principalSchema: "Intranet",
                principalTable: "AcademicHistories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
