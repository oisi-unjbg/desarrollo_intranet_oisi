using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_31082020_3 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "ActivityProcedures",
                schema: "DocumentaryProcedure",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivityProcedures", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserProcedureDerivations_ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                column: "ActivityProcedureId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserProcedureDerivations_ActivityProcedures_ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations",
                column: "ActivityProcedureId",
                principalSchema: "DocumentaryProcedure",
                principalTable: "ActivityProcedures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserProcedureDerivations_ActivityProcedures_ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropTable(
                name: "ActivityProcedures",
                schema: "DocumentaryProcedure");

            migrationBuilder.DropIndex(
                name: "IX_UserProcedureDerivations_ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");

            migrationBuilder.DropColumn(
                name: "ActivityProcedureId",
                schema: "DocumentaryProcedure",
                table: "UserProcedureDerivations");
        }
    }
}
