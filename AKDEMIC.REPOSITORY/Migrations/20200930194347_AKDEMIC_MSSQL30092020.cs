using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL30092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClientIp",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "TokenId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.AddColumn<bool>(
                name: "NeedReschedule",
                schema: "Intranet",
                table: "Classes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NeedReschedule",
                schema: "Generals",
                table: "Holidays",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "State",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                schema: "DocumentaryProcedure",
                table: "ExternalUsers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "DocumentaryProcedure",
                table: "ExternalUsers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumberOptional",
                schema: "DocumentaryProcedure",
                table: "ExternalUsers",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "UserExternalProcedureFiles",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserExternalProcedureId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    Path = table.Column<string>(nullable: true),
                    Size = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserExternalProcedureFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserExternalProcedureFiles_UserExternalProcedures_UserExternalProcedureId",
                        column: x => x.UserExternalProcedureId,
                        principalSchema: "DocumentaryProcedure",
                        principalTable: "UserExternalProcedures",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserExternalProcedureFiles_UserExternalProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserExternalProcedureFiles",
                column: "UserExternalProcedureId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserExternalProcedureFiles",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropColumn(
                name: "NeedReschedule",
                schema: "Intranet",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "NeedReschedule",
                schema: "Generals",
                table: "Holidays");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders");

            migrationBuilder.DropColumn(
                name: "Address",
                schema: "DocumentaryProcedure",
                table: "ExternalUsers");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "DocumentaryProcedure",
                table: "ExternalUsers");

            migrationBuilder.DropColumn(
                name: "PhoneNumberOptional",
                schema: "DocumentaryProcedure",
                table: "ExternalUsers");

            migrationBuilder.AddColumn<string>(
                name: "ClientIp",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TokenId",
                schema: "EconomicManagement",
                table: "CardPaymentHeaders",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
