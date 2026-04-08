using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_28092020_2 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardPaymentDetails_Concepts_ConceptId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails");

            migrationBuilder.DropIndex(
                name: "IX_CardPaymentDetails_ConceptId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails");

            migrationBuilder.DropColumn(
                name: "CardHolderEmail",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "CardHolderLastName",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "CardHolderName",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "ConceptId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails");

            migrationBuilder.AlterColumn<Guid>(
                name: "MedicalDiagnosisId",
                schema: "Intranet",
                table: "TopicConsults",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "SectionGroupId",
                schema: "Enrollment",
                table: "TmpEnrollments",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TmpEnrollments_SectionGroupId",
                schema: "Enrollment",
                table: "TmpEnrollments",
                column: "SectionGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_CardPaymentDetails_PaymentId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails",
                column: "PaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_CardPaymentDetails_Payments_PaymentId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails",
                column: "PaymentId",
                principalSchema: "EconomicManagement",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TmpEnrollments_SectionGroups_SectionGroupId",
                schema: "Enrollment",
                table: "TmpEnrollments",
                column: "SectionGroupId",
                principalSchema: "Enrollment",
                principalTable: "SectionGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardPaymentDetails_Payments_PaymentId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_TmpEnrollments_SectionGroups_SectionGroupId",
                schema: "Enrollment",
                table: "TmpEnrollments");

            migrationBuilder.DropIndex(
                name: "IX_TmpEnrollments_SectionGroupId",
                schema: "Enrollment",
                table: "TmpEnrollments");

            migrationBuilder.DropIndex(
                name: "IX_CardPaymentDetails_PaymentId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails");

            migrationBuilder.DropColumn(
                name: "SectionGroupId",
                schema: "Enrollment",
                table: "TmpEnrollments");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails");

            migrationBuilder.AlterColumn<Guid>(
                name: "MedicalDiagnosisId",
                schema: "Intranet",
                table: "TopicConsults",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardHolderEmail",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardHolderLastName",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardHolderName",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ConceptId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_CardPaymentDetails_ConceptId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails",
                column: "ConceptId");

            migrationBuilder.AddForeignKey(
                name: "FK_CardPaymentDetails_Concepts_ConceptId",
                schema: "EconomicManagement",
                table: "CardPaymentDetails",
                column: "ConceptId",
                principalSchema: "EconomicManagement",
                principalTable: "Concepts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
