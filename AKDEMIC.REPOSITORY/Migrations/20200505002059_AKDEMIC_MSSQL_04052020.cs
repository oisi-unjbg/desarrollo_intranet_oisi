using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_04052020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuthorPapers",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "CareerPapers",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "ContestUsers",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "SubjectPapers",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "Authors",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "Contests",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "Papers",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "Subjects",
                schema: "Laurassia");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "VForums",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "UnitId",
                schema: "Laurassia",
                table: "VExams",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "VExams",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "Readings",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "Enrollment",
                table: "CourseUnits",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "Enrollment",
                table: "CourseUnits",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "WorkerTrainings",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    TotalHours = table.Column<decimal>(nullable: false),
                    Type = table.Column<byte>(nullable: false),
                    StartTime = table.Column<DateTime>(nullable: false),
                    EndTime = table.Column<DateTime>(nullable: false),
                    Institution = table.Column<string>(nullable: true),
                    RegisterNumber = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerTrainings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerTrainings_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Readings_ContentId",
                schema: "Laurassia",
                table: "Readings",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerTrainings_UserId",
                schema: "Scale",
                table: "WorkerTrainings",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Readings_Contents_ContentId",
                schema: "Laurassia",
                table: "Readings",
                column: "ContentId",
                principalSchema: "Laurassia",
                principalTable: "Contents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Readings_Contents_ContentId",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropTable(
                name: "WorkerTrainings",
                schema: "Scale");

            migrationBuilder.DropIndex(
                name: "IX_Readings_ContentId",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropColumn(
                name: "ContentId",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "Enrollment",
                table: "CourseUnits");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "Enrollment",
                table: "CourseUnits");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "VForums",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<Guid>(
                name: "UnitId",
                schema: "Laurassia",
                table: "VExams",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "VExams",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                schema: "Laurassia",
                table: "VExams",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "Homeworks",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.CreateTable(
                name: "Authors",
                schema: "Laurassia",
                columns: table => new
                {
                    AuthorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    FirstSurname = table.Column<string>(type: "VARCHAR(20)", nullable: false),
                    MiddleName = table.Column<string>(type: "VARCHAR(20)", nullable: true),
                    SecondSurname = table.Column<string>(type: "VARCHAR(20)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Author", x => x.AuthorId);
                });

            migrationBuilder.CreateTable(
                name: "Contests",
                schema: "Laurassia",
                columns: table => new
                {
                    ContestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Award = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    DateBegin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    State = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contests", x => x.ContestId);
                });

            migrationBuilder.CreateTable(
                name: "Papers",
                schema: "Laurassia",
                columns: table => new
                {
                    PaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateCreated = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "VARCHAR(500)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paper", x => x.PaperId);
                });

            migrationBuilder.CreateTable(
                name: "Subjects",
                schema: "Laurassia",
                columns: table => new
                {
                    SubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "VARCHAR(500)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subject", x => x.SubjectId);
                });

            migrationBuilder.CreateTable(
                name: "ContestUsers",
                schema: "Laurassia",
                columns: table => new
                {
                    ContestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: true),
                    Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContestUsers", x => new { x.ContestId, x.UserId });
                    table.ForeignKey(
                        name: "FK_ContestUsers_Contests_ContestId",
                        column: x => x.ContestId,
                        principalSchema: "Laurassia",
                        principalTable: "Contests",
                        principalColumn: "ContestId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ContestUsers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AuthorPapers",
                schema: "Laurassia",
                columns: table => new
                {
                    AuthorPaperID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthorPaper", x => x.AuthorPaperID);
                    table.ForeignKey(
                        name: "FK_AuthorPaper_Author_AuthorId",
                        column: x => x.AuthorId,
                        principalSchema: "Laurassia",
                        principalTable: "Authors",
                        principalColumn: "AuthorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuthorPaper_Paper_PaperId",
                        column: x => x.PaperId,
                        principalSchema: "Laurassia",
                        principalTable: "Papers",
                        principalColumn: "PaperId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CareerPapers",
                schema: "Laurassia",
                columns: table => new
                {
                    CareerPaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CareerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareerPaper", x => x.CareerPaperId);
                    table.ForeignKey(
                        name: "FK_CareerPaper_Careers_CareerId",
                        column: x => x.CareerId,
                        principalSchema: "Generals",
                        principalTable: "Careers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CareerPaper_Paper_PaperId",
                        column: x => x.PaperId,
                        principalSchema: "Laurassia",
                        principalTable: "Papers",
                        principalColumn: "PaperId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SubjectPapers",
                schema: "Laurassia",
                columns: table => new
                {
                    SubjectPaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaperId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubjectPaper", x => x.SubjectPaperId);
                    table.ForeignKey(
                        name: "FK_SubjectPaper_Paper_PaperId",
                        column: x => x.PaperId,
                        principalSchema: "Laurassia",
                        principalTable: "Papers",
                        principalColumn: "PaperId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SubjectPaper_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalSchema: "Laurassia",
                        principalTable: "Subjects",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuthorPaper_AuthorId",
                schema: "Laurassia",
                table: "AuthorPapers",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_AuthorPaper_PaperId",
                schema: "Laurassia",
                table: "AuthorPapers",
                column: "PaperId");

            migrationBuilder.CreateIndex(
                name: "IX_CareerPaper_CareerId",
                schema: "Laurassia",
                table: "CareerPapers",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_CareerPaper_PaperId",
                schema: "Laurassia",
                table: "CareerPapers",
                column: "PaperId");

            migrationBuilder.CreateIndex(
                name: "IX_ContestUsers_UserId",
                schema: "Laurassia",
                table: "ContestUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectPaper_PaperId",
                schema: "Laurassia",
                table: "SubjectPapers",
                column: "PaperId");

            migrationBuilder.CreateIndex(
                name: "IX_SubjectPaper_SubjectId",
                schema: "Laurassia",
                table: "SubjectPapers",
                column: "SubjectId");
        }
    }
}
