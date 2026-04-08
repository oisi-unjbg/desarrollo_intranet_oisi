using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_14092021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_Teachers_TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserEvents_AspNetUsers_UserId",
                schema: "Intranet",
                table: "UserEvents");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserEvents",
                schema: "Intranet",
                table: "UserEvents");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionExamClassroomTeachers_TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropColumn(
                name: "TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.EnsureSchema(
                name: "TeachingResearch");

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Intranet",
                table: "UserEvents",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                schema: "Intranet",
                table: "UserEvents",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ExternalUserId",
                schema: "Intranet",
                table: "UserEvents",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Intranet",
                table: "Events",
                maxLength: 800,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                schema: "Intranet",
                table: "Events",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Enrollment",
                table: "CurriculumCompetencies",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserEvents",
                schema: "Intranet",
                table: "UserEvents",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AverageGradeCreditConfigurations",
                schema: "Enrollment",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Credits = table.Column<decimal>(nullable: false),
                    AverageGradeStart = table.Column<decimal>(nullable: false),
                    AverageGradeEnd = table.Column<decimal>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    GreaterThan = table.Column<bool>(nullable: false),
                    LessThan = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AverageGradeCreditConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PortalNews",
                schema: "Generals",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Title = table.Column<string>(maxLength: 100, nullable: true),
                    Description = table.Column<string>(maxLength: 800, nullable: true),
                    System = table.Column<int>(nullable: false),
                    PublishDate = table.Column<DateTime>(nullable: false),
                    Picture = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PortalNews", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Convocations",
                schema: "TeachingResearch",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeachingResearchConvocations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationQuestion",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ConvocationId = table.Column<Guid>(nullable: false),
                    IsRequired = table.Column<bool>(nullable: false),
                    Type = table.Column<byte>(nullable: false),
                    Description = table.Column<string>(maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationQuestion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocationQuestion_TeachingResearchConvocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeachingResearch",
                        principalTable: "Convocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationFiles",
                schema: "TeachingResearch",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    Path = table.Column<string>(nullable: true),
                    ConvocationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeachingResearchConvocationFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeachingResearchConvocationFiles_TeachingResearchConvocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeachingResearch",
                        principalTable: "Convocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationPostulant",
                schema: "TeachingResearch",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    TeacherId = table.Column<string>(nullable: true),
                    Status = table.Column<byte>(nullable: false, defaultValue: (byte)1),
                    ConvocationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeachingResearchPostulants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeachingResearchPostulants_TeachingResearchConvocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeachingResearch",
                        principalTable: "Convocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeachingResearchPostulants_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalSchema: "Generals",
                        principalTable: "Teachers",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationSupervisors",
                schema: "TeachingResearch",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    ConvocationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationSupervisors", x => new { x.UserId, x.ConvocationId });
                    table.ForeignKey(
                        name: "FK_TeachingResearchConvocationSupervisors_TeachingResearchConvocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeachingResearch",
                        principalTable: "Convocations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeachingResearchConvocationSupervisors_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationAnswers",
                schema: "TeachingResearch",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    ConvocationQuestionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeachingResearchConvocationAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeachingResearchConvocationAnswers_ConvocationQuestion_ConvocationQuestionId",
                        column: x => x.ConvocationQuestionId,
                        principalTable: "ConvocationQuestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationAnswerByUsers",
                schema: "TeachingResearch",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ConvocationQuestionId = table.Column<Guid>(nullable: false),
                    ConvocationAnswerId = table.Column<Guid>(nullable: true),
                    ConvocationPostulantId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeachingResearchConvocationAnswerByUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeachingResearchConvocationAnswerByUsers_TeachingResearchConvocationAnswers_ConvocationAnswerId",
                        column: x => x.ConvocationAnswerId,
                        principalSchema: "TeachingResearch",
                        principalTable: "ConvocationAnswers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeachingResearchConvocationAnswerByUsers_TeachingResearchPostulants_ConvocationPostulantId",
                        column: x => x.ConvocationPostulantId,
                        principalSchema: "TeachingResearch",
                        principalTable: "ConvocationPostulant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeachingResearchConvocationAnswerByUsers_ConvocationQuestion_ConvocationQuestionId",
                        column: x => x.ConvocationQuestionId,
                        principalTable: "ConvocationQuestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScaleExtraPerformanceEvaluationFields_TermId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_UserEvents_ExternalUserId",
                schema: "Intranet",
                table: "UserEvents",
                column: "ExternalUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserEvents_UserId",
                schema: "Intranet",
                table: "UserEvents",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionExamClassroomTeachers_UserId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationQuestion_ConvocationId",
                table: "ConvocationQuestion",
                column: "ConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_TeachingResearchConvocationAnswerByUsers_ConvocationAnswerId",
                schema: "TeachingResearch",
                table: "ConvocationAnswerByUsers",
                column: "ConvocationAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_TeachingResearchConvocationAnswerByUsers_ConvocationPostulantId",
                schema: "TeachingResearch",
                table: "ConvocationAnswerByUsers",
                column: "ConvocationPostulantId");

            migrationBuilder.CreateIndex(
                name: "IX_TeachingResearchConvocationAnswerByUsers_ConvocationQuestionId",
                schema: "TeachingResearch",
                table: "ConvocationAnswerByUsers",
                column: "ConvocationQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeachingResearchConvocationAnswers_ConvocationQuestionId",
                schema: "TeachingResearch",
                table: "ConvocationAnswers",
                column: "ConvocationQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeachingResearchConvocationFiles_ConvocationId",
                schema: "TeachingResearch",
                table: "ConvocationFiles",
                column: "ConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_TeachingResearchPostulants_ConvocationId",
                schema: "TeachingResearch",
                table: "ConvocationPostulant",
                column: "ConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_TeachingResearchPostulants_TeacherId",
                schema: "TeachingResearch",
                table: "ConvocationPostulant",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationSupervisors_ConvocationId",
                schema: "TeachingResearch",
                table: "ConvocationSupervisors",
                column: "ConvocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AspNetUsers_UserId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserEvents_ExternalUsers_ExternalUserId",
                schema: "Intranet",
                table: "UserEvents",
                column: "ExternalUserId",
                principalSchema: "Generals",
                principalTable: "ExternalUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserEvents_AspNetUsers_UserId",
                schema: "Intranet",
                table: "UserEvents",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ScaleExtraPerformanceEvaluationFields_Terms_TermId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_AspNetUsers_UserId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropForeignKey(
                name: "FK_UserEvents_ExternalUsers_ExternalUserId",
                schema: "Intranet",
                table: "UserEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_UserEvents_AspNetUsers_UserId",
                schema: "Intranet",
                table: "UserEvents");

            migrationBuilder.DropForeignKey(
                name: "FK_ScaleExtraPerformanceEvaluationFields_Terms_TermId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields");

            migrationBuilder.DropTable(
                name: "AverageGradeCreditConfigurations",
                schema: "Enrollment");

            migrationBuilder.DropTable(
                name: "PortalNews",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "ConvocationAnswerByUsers",
                schema: "TeachingResearch");

            migrationBuilder.DropTable(
                name: "ConvocationFiles",
                schema: "TeachingResearch");

            migrationBuilder.DropTable(
                name: "ConvocationSupervisors",
                schema: "TeachingResearch");

            migrationBuilder.DropTable(
                name: "ConvocationAnswers",
                schema: "TeachingResearch");

            migrationBuilder.DropTable(
                name: "ConvocationPostulant",
                schema: "TeachingResearch");

            migrationBuilder.DropTable(
                name: "ConvocationQuestion");

            migrationBuilder.DropTable(
                name: "Convocations",
                schema: "TeachingResearch");

            migrationBuilder.DropIndex(
                name: "IX_ScaleExtraPerformanceEvaluationFields_TermId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UserEvents",
                schema: "Intranet",
                table: "UserEvents");

            migrationBuilder.DropIndex(
                name: "IX_UserEvents_ExternalUserId",
                schema: "Intranet",
                table: "UserEvents");

            migrationBuilder.DropIndex(
                name: "IX_UserEvents_UserId",
                schema: "Intranet",
                table: "UserEvents");

            migrationBuilder.DropIndex(
                name: "IX_AdmissionExamClassroomTeachers_UserId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "Scale",
                table: "ScaleExtraPerformanceEvaluationFields");

            migrationBuilder.DropColumn(
                name: "Id",
                schema: "Intranet",
                table: "UserEvents");

            migrationBuilder.DropColumn(
                name: "ExternalUserId",
                schema: "Intranet",
                table: "UserEvents");

            migrationBuilder.DropColumn(
                name: "IsPublic",
                schema: "Intranet",
                table: "Events");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Enrollment",
                table: "CurriculumCompetencies");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                schema: "Intranet",
                table: "UserEvents",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Intranet",
                table: "Events",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 800,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_UserEvents",
                schema: "Intranet",
                table: "UserEvents",
                columns: new[] { "UserId", "EventId" });

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionExamClassroomTeachers_TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_AdmissionExamClassroomTeachers_Teachers_TeacherId",
                schema: "Admission",
                table: "AdmissionExamClassroomTeachers",
                column: "TeacherId",
                principalSchema: "Generals",
                principalTable: "Teachers",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_UserEvents_AspNetUsers_UserId",
                schema: "Intranet",
                table: "UserEvents",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
