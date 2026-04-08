using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_20112020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RubricItemStudents_HomeworkStudent_HomeworkStudentId1",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropIndex(
                name: "IX_RubricItemStudents_HomeworkStudentId1",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropColumn(
                name: "HomeworkStudentId1",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.RenameColumn(
                name: "Url",
                schema: "Laurassia",
                table: "Homeworks",
                newName: "FileUrl");

            migrationBuilder.RenameColumn(
                name: "Url",
                schema: "Laurassia",
                table: "HomeworkStudents",
                newName: "FileUrl");

            migrationBuilder.AlterColumn<int>(
                name: "Score",
                schema: "Laurassia",
                table: "RubricItemStudents",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<Guid>(
                name: "HomeworkStudentId",
                schema: "Laurassia",
                table: "RubricItemStudents",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                schema: "Laurassia",
                table: "RubricItemStudents",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RubricItemDetailId",
                schema: "Laurassia",
                table: "RubricItemStudents",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Score",
                schema: "Laurassia",
                table: "RubricItems",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<int>(
                name: "Score",
                schema: "Laurassia",
                table: "HomeworkStudents",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "QualificationTeacherId",
                schema: "Laurassia",
                table: "HomeworkStudents",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "QualificationDate",
                schema: "Laurassia",
                table: "HomeworkStudents",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                schema: "Laurassia",
                table: "HomeworkStudents",
                nullable: true);

            migrationBuilder.AlterColumn<byte>(
                name: "Intent",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: true);

            //migrationBuilder.AddColumn<string>(
            //    name: "FileUrl",
            //    schema: "Laurassia",
            //    table: "Homeworks",
            //    nullable: true);

            migrationBuilder.CreateTable(
                name: "RubricItemDetails",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    RubricItemId = table.Column<Guid>(nullable: false),
                    Score = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RubricItemDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RubricItemDetails_RubricItem_RubricItemId",
                        column: x => x.RubricItemId,
                        principalSchema: "Laurassia",
                        principalTable: "RubricItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RubricItemStudents_HomeworkStudentId",
                schema: "Laurassia",
                table: "RubricItemStudents",
                column: "HomeworkStudentId");

            migrationBuilder.CreateIndex(
                name: "IX_RubricItemStudents_RubricItemDetailId",
                schema: "Laurassia",
                table: "RubricItemStudents",
                column: "RubricItemDetailId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeworkStudent_QualificationTeacherId",
                schema: "Laurassia",
                table: "HomeworkStudents",
                column: "QualificationTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_RubricItemDetails_RubricItemId",
                schema: "Laurassia",
                table: "RubricItemDetails",
                column: "RubricItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_HomeworkStudent_AspNetUsers_QualificationTeacherId",
                schema: "Laurassia",
                table: "HomeworkStudents",
                column: "QualificationTeacherId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RubricItemStudents_HomeworkStudent_HomeworkStudentId",
                schema: "Laurassia",
                table: "RubricItemStudents",
                column: "HomeworkStudentId",
                principalSchema: "Laurassia",
                principalTable: "HomeworkStudents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RubricItemStudents_RubricItemDetails_RubricItemDetailId",
                schema: "Laurassia",
                table: "RubricItemStudents",
                column: "RubricItemDetailId",
                principalSchema: "Laurassia",
                principalTable: "RubricItemDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_HomeworkStudent_AspNetUsers_QualificationTeacherId",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_RubricItemStudents_HomeworkStudent_HomeworkStudentId",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_RubricItemStudents_RubricItemDetails_RubricItemDetailId",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropTable(
                name: "RubricItemDetails",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_RubricItemStudents_HomeworkStudentId",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropIndex(
                name: "IX_RubricItemStudents_RubricItemDetailId",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropIndex(
                name: "IX_HomeworkStudent_QualificationTeacherId",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "Feedback",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropColumn(
                name: "RubricItemDetailId",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropColumn(
                name: "FileName",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "FileName",
                schema: "Laurassia",
                table: "Homeworks");

            //migrationBuilder.DropColumn(
            //    name: "FileUrl",
            //    schema: "Laurassia",
            //    table: "Homeworks");

            migrationBuilder.RenameColumn(
                name: "FileUrl",
                schema: "Laurassia",
                table: "HomeworkStudents",
                newName: "Url");

            migrationBuilder.AlterColumn<decimal>(
                name: "Score",
                schema: "Laurassia",
                table: "RubricItemStudents",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<string>(
                name: "HomeworkStudentId",
                schema: "Laurassia",
                table: "RubricItemStudents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<Guid>(
                name: "HomeworkStudentId1",
                schema: "Laurassia",
                table: "RubricItemStudents",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Score",
                schema: "Laurassia",
                table: "RubricItems",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(int));

            migrationBuilder.AlterColumn<decimal>(
                name: "Score",
                schema: "Laurassia",
                table: "HomeworkStudents",
                type: "decimal(18,2)",
                nullable: true,
                oldClrType: typeof(int),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "QualificationTeacherId",
                schema: "Laurassia",
                table: "HomeworkStudents",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "QualificationDate",
                schema: "Laurassia",
                table: "HomeworkStudents",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Intent",
                schema: "Laurassia",
                table: "Homeworks",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte));

            migrationBuilder.AddColumn<string>(
                name: "State",
                schema: "Laurassia",
                table: "Homeworks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.RenameColumn(
                name: "FileUrl",
                schema: "Laurassia",
                table: "Homeworks",
                newName: "Url");

            migrationBuilder.CreateIndex(
                name: "IX_RubricItemStudents_HomeworkStudentId1",
                schema: "Laurassia",
                table: "RubricItemStudents",
                column: "HomeworkStudentId1");

            migrationBuilder.AddForeignKey(
                name: "FK_RubricItemStudents_HomeworkStudent_HomeworkStudentId1",
                schema: "Laurassia",
                table: "RubricItemStudents",
                column: "HomeworkStudentId1",
                principalSchema: "Laurassia",
                principalTable: "HomeworkStudents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
