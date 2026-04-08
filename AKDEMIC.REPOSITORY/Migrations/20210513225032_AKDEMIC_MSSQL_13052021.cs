using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_13052021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UrlVideo",
                schema: "Intranet",
                table: "Events",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EventFiles",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    EventId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    UrlFile = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EventFiles_Events_EventId",
                        column: x => x.EventId,
                        principalSchema: "Intranet",
                        principalTable: "Events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvestigationActivityTypes",
                schema: "Investigation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestigationActivityTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InvestigationActivities",
                schema: "Investigation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    ActivityTypeId = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    Objectives = table.Column<string>(nullable: true),
                    Group = table.Column<bool>(nullable: false),
                    SectionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestigationActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestigationActivities_InvestigationActivityTypes_ActivityTypeId",
                        column: x => x.ActivityTypeId,
                        principalSchema: "Investigation",
                        principalTable: "InvestigationActivityTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvestigationActivities_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvestigationActivityFiles",
                schema: "Investigation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ActivityId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestigationActivityFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestigationActivityFiles_InvestigationActivities_ActivityId",
                        column: x => x.ActivityId,
                        principalSchema: "Investigation",
                        principalTable: "InvestigationActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvestigationStudentActivities",
                schema: "Investigation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ActivityId = table.Column<Guid>(nullable: false),
                    StudentId = table.Column<Guid>(nullable: false),
                    Status = table.Column<byte>(nullable: false),
                    Qualification = table.Column<decimal>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestigationStudentActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestigationStudentActivities_InvestigationActivities_ActivityId",
                        column: x => x.ActivityId,
                        principalSchema: "Investigation",
                        principalTable: "InvestigationActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InvestigationStudentActivities_Students_StudentId",
                        column: x => x.StudentId,
                        principalSchema: "Generals",
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvestigationStudentActivityFiles",
                schema: "Investigation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    StudentActivityId = table.Column<Guid>(nullable: false),
                    FileUrl = table.Column<string>(nullable: true),
                    FileName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestigationStudentActivityFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestigationStudentActivityFiles_InvestigationStudentActivities_StudentActivityId",
                        column: x => x.StudentActivityId,
                        principalSchema: "Investigation",
                        principalTable: "InvestigationStudentActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvestigationStudentFeedbackActivities",
                schema: "Investigation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    StudentActivityId = table.Column<Guid>(nullable: false),
                    DateTime = table.Column<DateTime>(nullable: false),
                    Comment = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestigationStudentFeedbackActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestigationStudentFeedbackActivities_InvestigationStudentActivities_StudentActivityId",
                        column: x => x.StudentActivityId,
                        principalSchema: "Investigation",
                        principalTable: "InvestigationStudentActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InvestigationStudentFeedbackActivityFiles",
                schema: "Investigation",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    StudentFeedbackActivityId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InvestigationStudentFeedbackActivityFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InvestigationStudentFeedbackActivityFiles_InvestigationStudentFeedbackActivities_StudentFeedbackActivityId",
                        column: x => x.StudentFeedbackActivityId,
                        principalSchema: "Investigation",
                        principalTable: "InvestigationStudentFeedbackActivities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EventFiles_EventId",
                schema: "Intranet",
                table: "EventFiles",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestigationActivities_ActivityTypeId",
                schema: "Investigation",
                table: "InvestigationActivities",
                column: "ActivityTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestigationActivities_SectionId",
                schema: "Investigation",
                table: "InvestigationActivities",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestigationActivityFiles_ActivityId",
                schema: "Investigation",
                table: "InvestigationActivityFiles",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestigationStudentActivities_ActivityId",
                schema: "Investigation",
                table: "InvestigationStudentActivities",
                column: "ActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestigationStudentActivities_StudentId",
                schema: "Investigation",
                table: "InvestigationStudentActivities",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestigationStudentActivityFiles_StudentActivityId",
                schema: "Investigation",
                table: "InvestigationStudentActivityFiles",
                column: "StudentActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestigationStudentFeedbackActivities_StudentActivityId",
                schema: "Investigation",
                table: "InvestigationStudentFeedbackActivities",
                column: "StudentActivityId");

            migrationBuilder.CreateIndex(
                name: "IX_InvestigationStudentFeedbackActivityFiles_StudentFeedbackActivityId",
                schema: "Investigation",
                table: "InvestigationStudentFeedbackActivityFiles",
                column: "StudentFeedbackActivityId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EventFiles",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "InvestigationActivityFiles",
                schema: "Investigation");

            migrationBuilder.DropTable(
                name: "InvestigationStudentActivityFiles",
                schema: "Investigation");

            migrationBuilder.DropTable(
                name: "InvestigationStudentFeedbackActivityFiles",
                schema: "Investigation");

            migrationBuilder.DropTable(
                name: "InvestigationStudentFeedbackActivities",
                schema: "Investigation");

            migrationBuilder.DropTable(
                name: "InvestigationStudentActivities",
                schema: "Investigation");

            migrationBuilder.DropTable(
                name: "InvestigationActivities",
                schema: "Investigation");

            migrationBuilder.DropTable(
                name: "InvestigationActivityTypes",
                schema: "Investigation");

            migrationBuilder.DropColumn(
                name: "UrlVideo",
                schema: "Intranet",
                table: "Events");
        }
    }
}
