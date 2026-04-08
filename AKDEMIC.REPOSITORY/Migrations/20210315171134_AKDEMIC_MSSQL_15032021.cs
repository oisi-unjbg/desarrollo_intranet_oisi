using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_15032021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BannerImage",
                schema: "Enrollment",
                table: "Courses",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ApplicationTermSurveys",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ApplicationTermId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationTermSurveys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationTermSurveys_ApplicationTerms_ApplicationTermId",
                        column: x => x.ApplicationTermId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTerms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VForumChildFiles",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    VForumChildId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VForumChildFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VForumChildFiles_VForumChildren_VForumChildId",
                        column: x => x.VForumChildId,
                        principalSchema: "Laurassia",
                        principalTable: "VForumChildren",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VForumFiles",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    VForumId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    FileUrl = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VForumFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VForumFiles_VForum_VForumId",
                        column: x => x.VForumId,
                        principalSchema: "Laurassia",
                        principalTable: "VForums",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationTermSurveyQuestions",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false),
                    ApplicationTermSurveyId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationTermSurveyQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationTermSurveyQuestions_ApplicationTermSurveys_ApplicationTermSurveyId",
                        column: x => x.ApplicationTermSurveyId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTermSurveys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationTermSurveyUsers",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    PostulantId = table.Column<Guid>(nullable: false),
                    ApplicationTermSurveyId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationTermSurveyUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationTermSurveyUsers_ApplicationTermSurveys_ApplicationTermSurveyId",
                        column: x => x.ApplicationTermSurveyId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTermSurveys",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationTermSurveyUsers_Postulants_PostulantId",
                        column: x => x.PostulantId,
                        principalSchema: "Admission",
                        principalTable: "Postulants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationTermSurveyAnswers",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ApplicationTermSurveyQuestionId = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationTermSurveyAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationTermSurveyAnswers_ApplicationTermSurveyQuestions_ApplicationTermSurveyQuestionId",
                        column: x => x.ApplicationTermSurveyQuestionId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTermSurveyQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplicationTermSurveyAnswerByUsers",
                schema: "Admission",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ApplicationTermSurveyUserId = table.Column<Guid>(nullable: false),
                    ApplicationTermSurveyQuestionId = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    ApplicationTermSurveyAnswerId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicationTermSurveyAnswerByUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyAnswers_ApplicationTermSurveyAnswerId",
                        column: x => x.ApplicationTermSurveyAnswerId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTermSurveyAnswers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyQuestions_ApplicationTermSurveyQuestionId",
                        column: x => x.ApplicationTermSurveyQuestionId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTermSurveyQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyUsers_ApplicationTermSurveyUserId",
                        column: x => x.ApplicationTermSurveyUserId,
                        principalSchema: "Admission",
                        principalTable: "ApplicationTermSurveyUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyAnswerId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                column: "ApplicationTermSurveyAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyQuestionId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                column: "ApplicationTermSurveyQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermSurveyAnswerByUsers_ApplicationTermSurveyUserId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswerByUsers",
                column: "ApplicationTermSurveyUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermSurveyAnswers_ApplicationTermSurveyQuestionId",
                schema: "Admission",
                table: "ApplicationTermSurveyAnswers",
                column: "ApplicationTermSurveyQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermSurveyQuestions_ApplicationTermSurveyId",
                schema: "Admission",
                table: "ApplicationTermSurveyQuestions",
                column: "ApplicationTermSurveyId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermSurveys_ApplicationTermId",
                schema: "Admission",
                table: "ApplicationTermSurveys",
                column: "ApplicationTermId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermSurveyUsers_ApplicationTermSurveyId",
                schema: "Admission",
                table: "ApplicationTermSurveyUsers",
                column: "ApplicationTermSurveyId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationTermSurveyUsers_PostulantId",
                schema: "Admission",
                table: "ApplicationTermSurveyUsers",
                column: "PostulantId");

            migrationBuilder.CreateIndex(
                name: "IX_VForumChildFiles_VForumChildId",
                schema: "Laurassia",
                table: "VForumChildFiles",
                column: "VForumChildId");

            migrationBuilder.CreateIndex(
                name: "IX_VForumFiles_VForumId",
                schema: "Laurassia",
                table: "VForumFiles",
                column: "VForumId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApplicationTermSurveyAnswerByUsers",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "VForumChildFiles",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "VForumFiles",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "ApplicationTermSurveyAnswers",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "ApplicationTermSurveyUsers",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "ApplicationTermSurveyQuestions",
                schema: "Admission");

            migrationBuilder.DropTable(
                name: "ApplicationTermSurveys",
                schema: "Admission");

            migrationBuilder.DropColumn(
                name: "BannerImage",
                schema: "Enrollment",
                table: "Courses");
        }
    }
}
