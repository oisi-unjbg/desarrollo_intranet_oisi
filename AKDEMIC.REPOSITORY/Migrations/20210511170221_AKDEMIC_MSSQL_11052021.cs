using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_11052021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "TeacherHiring");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                schema: "EconomicManagement",
                table: "Suppliers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "EconomicManagement",
                table: "Suppliers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                schema: "EconomicManagement",
                table: "Suppliers",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "State",
                schema: "EconomicManagement",
                table: "Suppliers",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierCategoryId",
                schema: "EconomicManagement",
                table: "Suppliers",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RelatedOrderId",
                schema: "EconomicManagement",
                table: "Expenses",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SupplierCategories",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Convocation",
                schema: "TeacherHiring",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    MinScore = table.Column<decimal>(nullable: false),
                    Requirements = table.Column<string>(nullable: true),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Convocations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationDocuments",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ConvocationId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Url = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationDocuments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocationDocuments_Convocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeacherHiring",
                        principalTable: "Convocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantTeachers",
                schema: "TeacherHiring",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    ConvocationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantTeachers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApplicantTeachers_Convocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeacherHiring",
                        principalTable: "Convocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ApplicantTeachers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationAcademicDeparments",
                schema: "TeacherHiring",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    AcademicDepartmentId = table.Column<Guid>(nullable: false),
                    ConvocationId = table.Column<Guid>(nullable: false),
                    Vacancies = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationAcademicDeparments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocationAcademicDeparments_AcademicDepartments_AcademicDepartmentId",
                        column: x => x.AcademicDepartmentId,
                        principalSchema: "Scale",
                        principalTable: "AcademicDepartments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConvocationAcademicDeparments_Convocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeacherHiring",
                        principalTable: "Convocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationCalendar",
                schema: "TeacherHiring",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ConvocationId = table.Column<Guid>(nullable: false),
                    StartDate = table.Column<DateTime>(nullable: false),
                    EndDate = table.Column<DateTime>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationCalendars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocationCalendars_Convocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeacherHiring",
                        principalTable: "Convocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationComitees",
                schema: "TeacherHiring",
                columns: table => new
                {
                    UserId = table.Column<string>(nullable: false),
                    ConvocationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationComitees", x => new { x.ConvocationId, x.UserId });
                    table.ForeignKey(
                        name: "FK_ConvocationComitees_Convocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeacherHiring",
                        principalTable: "Convocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConvocationComitees_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationSections",
                schema: "TeacherHiring",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Title = table.Column<string>(nullable: true),
                    ConvocationId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationSections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocationSections_Convocations_ConvocationId",
                        column: x => x.ConvocationId,
                        principalSchema: "TeacherHiring",
                        principalTable: "Convocation",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationQuestions",
                schema: "TeacherHiring",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    ConvocationSectionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationQuestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocationQuestions_ConvocationSections_ConvocationSectionId",
                        column: x => x.ConvocationSectionId,
                        principalSchema: "TeacherHiring",
                        principalTable: "ConvocationSections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationAnswers",
                schema: "TeacherHiring",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    ConvocationQuestionId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocationAnswers_ConvocationQuestions_ConvocationQuestionId",
                        column: x => x.ConvocationQuestionId,
                        principalSchema: "TeacherHiring",
                        principalTable: "ConvocationQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvocationAnswerByUser",
                schema: "TeacherHiring",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    ConvocationQuestionId = table.Column<Guid>(nullable: false),
                    AnswerDescription = table.Column<string>(nullable: true),
                    ConvocationAnswerId = table.Column<Guid>(nullable: true),
                    ApplicantTeacherId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvocationAnswerByUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvocationAnswerByUsers_ApplicantTeachers_ApplicantTeacherId",
                        column: x => x.ApplicantTeacherId,
                        principalSchema: "TeacherHiring",
                        principalTable: "ApplicantTeachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConvocationAnswerByUsers_ConvocationAnswers_ConvocationAnswerId",
                        column: x => x.ConvocationAnswerId,
                        principalSchema: "TeacherHiring",
                        principalTable: "ConvocationAnswers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConvocationAnswerByUsers_ConvocationQuestions_ConvocationQuestionId",
                        column: x => x.ConvocationQuestionId,
                        principalSchema: "TeacherHiring",
                        principalTable: "ConvocationQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_SupplierCategoryId",
                schema: "EconomicManagement",
                table: "Suppliers",
                column: "SupplierCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_RelatedOrderId",
                schema: "EconomicManagement",
                table: "Expenses",
                column: "RelatedOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationDocuments_ConvocationId",
                table: "ConvocationDocuments",
                column: "ConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantTeachers_ConvocationId",
                schema: "TeacherHiring",
                table: "ApplicantTeachers",
                column: "ConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantTeachers_UserId",
                schema: "TeacherHiring",
                table: "ApplicantTeachers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationAcademicDeparments_AcademicDepartmentId",
                schema: "TeacherHiring",
                table: "ConvocationAcademicDeparments",
                column: "AcademicDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationAcademicDeparments_ConvocationId",
                schema: "TeacherHiring",
                table: "ConvocationAcademicDeparments",
                column: "ConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationAnswerByUsers_ApplicantTeacherId",
                schema: "TeacherHiring",
                table: "ConvocationAnswerByUser",
                column: "ApplicantTeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationAnswerByUsers_ConvocationAnswerId",
                schema: "TeacherHiring",
                table: "ConvocationAnswerByUser",
                column: "ConvocationAnswerId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationAnswerByUsers_ConvocationQuestionId",
                schema: "TeacherHiring",
                table: "ConvocationAnswerByUser",
                column: "ConvocationQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationAnswers_ConvocationQuestionId",
                schema: "TeacherHiring",
                table: "ConvocationAnswers",
                column: "ConvocationQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationCalendars_ConvocationId",
                schema: "TeacherHiring",
                table: "ConvocationCalendar",
                column: "ConvocationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationComitees_UserId",
                schema: "TeacherHiring",
                table: "ConvocationComitees",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationQuestions_ConvocationSectionId",
                schema: "TeacherHiring",
                table: "ConvocationQuestions",
                column: "ConvocationSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvocationSections_ConvocationId",
                schema: "TeacherHiring",
                table: "ConvocationSections",
                column: "ConvocationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Orders_RelatedOrderId",
                schema: "EconomicManagement",
                table: "Expenses",
                column: "RelatedOrderId",
                principalSchema: "EconomicManagement",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_SupplierCategories_SupplierCategoryId",
                schema: "EconomicManagement",
                table: "Suppliers",
                column: "SupplierCategoryId",
                principalSchema: "EconomicManagement",
                principalTable: "SupplierCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Orders_RelatedOrderId",
                schema: "EconomicManagement",
                table: "Expenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_SupplierCategories_SupplierCategoryId",
                schema: "EconomicManagement",
                table: "Suppliers");

            migrationBuilder.DropTable(
                name: "ConvocationDocuments");

            migrationBuilder.DropTable(
                name: "SupplierCategories",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "ConvocationAcademicDeparments",
                schema: "TeacherHiring");

            migrationBuilder.DropTable(
                name: "ConvocationAnswerByUser",
                schema: "TeacherHiring");

            migrationBuilder.DropTable(
                name: "ConvocationCalendar",
                schema: "TeacherHiring");

            migrationBuilder.DropTable(
                name: "ConvocationComitees",
                schema: "TeacherHiring");

            migrationBuilder.DropTable(
                name: "ApplicantTeachers",
                schema: "TeacherHiring");

            migrationBuilder.DropTable(
                name: "ConvocationAnswers",
                schema: "TeacherHiring");

            migrationBuilder.DropTable(
                name: "ConvocationQuestions",
                schema: "TeacherHiring");

            migrationBuilder.DropTable(
                name: "ConvocationSections",
                schema: "TeacherHiring");

            migrationBuilder.DropTable(
                name: "Convocation",
                schema: "TeacherHiring");

            migrationBuilder.DropIndex(
                name: "IX_Suppliers_SupplierCategoryId",
                schema: "EconomicManagement",
                table: "Suppliers");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_RelatedOrderId",
                schema: "EconomicManagement",
                table: "Expenses");

            migrationBuilder.DropColumn(
                name: "Address",
                schema: "EconomicManagement",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "EconomicManagement",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                schema: "EconomicManagement",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "State",
                schema: "EconomicManagement",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "SupplierCategoryId",
                schema: "EconomicManagement",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "RelatedOrderId",
                schema: "EconomicManagement",
                table: "Expenses");
        }
    }
}
