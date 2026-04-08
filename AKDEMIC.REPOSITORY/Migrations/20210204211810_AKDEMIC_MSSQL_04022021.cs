using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_04022021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_Invoices_RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropIndex(
                name: "IX_Incomes_RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropColumn(
                name: "TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropColumn(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropColumn(
                name: "RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.AlterColumn<decimal>(
                name: "Credits",
                schema: "Scale",
                table: "WorkerTrainings",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Credits",
                schema: "Scale",
                table: "WorkerDiplomates",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "QuestionLimit",
                schema: "Laurassia",
                table: "VExams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observations",
                schema: "JobExchange",
                table: "Companies",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "State",
                schema: "JobExchange",
                table: "Companies",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MyProperty",
                schema: "JobExchange",
                table: "Abilities",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "JobExchange",
                table: "Abilities",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "OldGrade",
                schema: "Intranet",
                table: "GradeCorrections",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "SuneduCode",
                schema: "Generals",
                table: "AcademicPrograms",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "Generals",
                table: "AcademicPrograms",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "SuneduCode",
                schema: "Enrollment",
                table: "Faculties",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "EconomicManagement",
                table: "SerialNumbers",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "EconomicManagement",
                table: "SerialNumbers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "EconomicManagement",
                table: "SerialNumbers",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsBankSerialNumber",
                schema: "EconomicManagement",
                table: "SerialNumbers",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "EconomicManagement",
                table: "SerialNumbers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "EconomicManagement",
                table: "SerialNumbers",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PaymentId",
                schema: "EconomicManagement",
                table: "Incomes",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AnswerType",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "InternProcedureAnswerd",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "ReceivedOrderHistories",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    ReceivedOrderId = table.Column<Guid>(nullable: false),
                    QuantityReceivedPrev = table.Column<int>(nullable: false),
                    QuantityReceivedPost = table.Column<int>(nullable: false),
                    Observation = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceivedOrderHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceivedOrderHistories_ReceivedOrders_ReceivedOrderId",
                        column: x => x.ReceivedOrderId,
                        principalSchema: "EconomicManagement",
                        principalTable: "ReceivedOrders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReceivedOrderHistories_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_PaymentId",
                schema: "EconomicManagement",
                table: "Incomes",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivedOrderHistories_ReceivedOrderId",
                schema: "EconomicManagement",
                table: "ReceivedOrderHistories",
                column: "ReceivedOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivedOrderHistories_UserId",
                schema: "EconomicManagement",
                table: "ReceivedOrderHistories",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_Payments_PaymentId",
                schema: "EconomicManagement",
                table: "Incomes",
                column: "PaymentId",
                principalSchema: "EconomicManagement",
                principalTable: "Payments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incomes_Payments_PaymentId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropTable(
                name: "ReceivedOrderHistories",
                schema: "EconomicManagement");

            migrationBuilder.DropIndex(
                name: "IX_Incomes_PaymentId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropColumn(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties");

            migrationBuilder.DropColumn(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles");

            migrationBuilder.DropColumn(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees");

            migrationBuilder.DropColumn(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees");

            migrationBuilder.DropColumn(
                name: "DiplomaNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees");

            migrationBuilder.DropColumn(
                name: "QuestionLimit",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "Observations",
                schema: "JobExchange",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "JobExchange",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "MyProperty",
                schema: "JobExchange",
                table: "Abilities");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "JobExchange",
                table: "Abilities");

            migrationBuilder.DropColumn(
                name: "OldGrade",
                schema: "Intranet",
                table: "GradeCorrections");

            migrationBuilder.DropColumn(
                name: "SuneduCode",
                schema: "Generals",
                table: "AcademicPrograms");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Generals",
                table: "AcademicPrograms");

            migrationBuilder.DropColumn(
                name: "SuneduCode",
                schema: "Enrollment",
                table: "Faculties");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "EconomicManagement",
                table: "SerialNumbers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "EconomicManagement",
                table: "SerialNumbers");

            migrationBuilder.DropColumn(
                name: "IsBankSerialNumber",
                schema: "EconomicManagement",
                table: "SerialNumbers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "EconomicManagement",
                table: "SerialNumbers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "EconomicManagement",
                table: "SerialNumbers");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                schema: "EconomicManagement",
                table: "Incomes");

            migrationBuilder.DropColumn(
                name: "AnswerType",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures");

            migrationBuilder.DropColumn(
                name: "InternProcedureAnswerd",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures");

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<int>(
                name: "Credits",
                schema: "Scale",
                table: "WorkerTrainings",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AlterColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerSecondSpecialties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerProfessionalTitles",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerMasterDegrees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerDoctoralDegrees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Credits",
                schema: "Scale",
                table: "WorkerDiplomates",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AlterColumn<string>(
                name: "FolioNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int));

            migrationBuilder.AddColumn<string>(
                name: "DiplomatNumber",
                schema: "Scale",
                table: "WorkerBachelorDegrees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "EconomicManagement",
                table: "SerialNumbers",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes",
                column: "RelatedInvoiceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incomes_Invoices_RelatedInvoiceId",
                schema: "EconomicManagement",
                table: "Incomes",
                column: "RelatedInvoiceId",
                principalSchema: "Intranet",
                principalTable: "Invoices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
