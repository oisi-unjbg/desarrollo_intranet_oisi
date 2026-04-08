using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_14102020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                schema: "Intranet",
                table: "ExternalPersons",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "ClassroomTypes",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "Buildings",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<bool>(
                name: "WasExonerated",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FromExternal",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ExoneratePayments",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Observations = table.Column<string>(nullable: true),
                    File = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExoneratePayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExoneratePayments_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstitutionalWelfareProducts",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstitutionalWelfareProducts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VirtualClassRecordings",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    VirtualClassId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Url = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VirtualClassRecordings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VirtualClassRecordings_VirtualClass_VirtualClassId",
                        column: x => x.VirtualClassId,
                        principalSchema: "Laurassia",
                        principalTable: "VirtualClasses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InstitutionalWelfareUserProducts",
                schema: "InstitutionalWelfare",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<string>(nullable: true),
                    InstitutionalWelfareProductId = table.Column<Guid>(nullable: false),
                    StartTime = table.Column<DateTime>(nullable: false),
                    EndTime = table.Column<DateTime>(nullable: false),
                    ReturnDate = table.Column<DateTime>(nullable: true),
                    Quantity = table.Column<int>(nullable: false),
                    WasReturned = table.Column<bool>(nullable: false),
                    Commentary = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InstitutionalWelfareUserProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InstitutionalWelfareUserProducts_InstitutionalWelfareProducts_InstitutionalWelfareProductId",
                        column: x => x.InstitutionalWelfareProductId,
                        principalSchema: "InstitutionalWelfare",
                        principalTable: "InstitutionalWelfareProducts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InstitutionalWelfareUserProducts_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExoneratePayments_UserId",
                schema: "EconomicManagement",
                table: "ExoneratePayments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionalWelfareUserProducts_InstitutionalWelfareProductId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareUserProducts",
                column: "InstitutionalWelfareProductId");

            migrationBuilder.CreateIndex(
                name: "IX_InstitutionalWelfareUserProducts_UserId",
                schema: "InstitutionalWelfare",
                table: "InstitutionalWelfareUserProducts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_VirtualClassRecordings_VirtualClassId",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                column: "VirtualClassId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExoneratePayments",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "InstitutionalWelfareUserProducts",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropTable(
                name: "VirtualClassRecordings",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "InstitutionalWelfareProducts",
                schema: "InstitutionalWelfare");

            migrationBuilder.DropColumn(
                name: "WasExonerated",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "FromExternal",
                schema: "DocumentaryProcedure",
                table: "InternalProcedures");

            migrationBuilder.AlterColumn<int>(
                name: "Phone",
                schema: "Intranet",
                table: "ExternalPersons",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "ClassroomTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "Buildings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 250);
        }
    }
}
