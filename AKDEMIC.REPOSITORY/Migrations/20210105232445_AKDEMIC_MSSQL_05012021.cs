using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_05012021 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TutoringAttendances_TutoringStudents_TutoringStudentTempId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringSessionStudents_TutoringStudents_TutoringStudentTempId2",
                schema: "Tutoring",
                table: "TutoringSessionStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropTable(
                name: "OrderChangeFiles",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "OrderChanges",
                schema: "EconomicManagement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TutorTutoringStudents",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropColumn(
                name: "TutoringStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropColumn(
                name: "TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents");

            migrationBuilder.DropColumn(
                name: "TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropColumn(
                name: "Type",
                schema: "Tutoring",
                table: "TutoringCoordinators");

            migrationBuilder.DropColumn(
                name: "DeliveryObservation",
                schema: "EconomicManagement",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IsDelivered",
                schema: "EconomicManagement",
                table: "Orders");

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringMessages",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringMessages",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Observation",
                schema: "EconomicManagement",
                table: "Orders",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "DocumentaryProcedure",
                table: "Dependencies",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasDisability",
                schema: "Admission",
                table: "AdmissionTypes",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "MinimumScore",
                schema: "Admission",
                table: "AdmissionExams",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TutorTutoringStudents",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutorId", "TutoringStudentStudentId", "TutoringStudentTermId" });

            migrationBuilder.CreateTable(
                name: "OrderChangeHistories",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    OrderId = table.Column<Guid>(nullable: false),
                    Description = table.Column<string>(nullable: true),
                    StatusPre = table.Column<int>(nullable: false),
                    StatusPost = table.Column<int>(nullable: false),
                    NumberFreckle = table.Column<string>(nullable: true),
                    Datetime = table.Column<string>(nullable: true),
                    NumberGuide = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderChanges_Orders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BeginningAnnouncementRoles",
                schema: "Generals",
                columns: table => new
                {
                    RoleId = table.Column<string>(nullable: false),
                    BeginningAnnouncementId = table.Column<Guid>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BeginningAnnouncementRoles", x => new { x.BeginningAnnouncementId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_BeginningAnnouncementRoles_BeginningAnnouncements_BeginningAnnouncementId",
                        column: x => x.BeginningAnnouncementId,
                        principalSchema: "Generals",
                        principalTable: "BeginningAnnouncements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BeginningAnnouncementRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GradeRectifications",
                schema: "Intranet",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    AcademicHistoryId = table.Column<Guid>(nullable: false),
                    GradeId = table.Column<Guid>(nullable: true),
                    EvaluationId = table.Column<Guid>(nullable: true),
                    SubstituteExamId = table.Column<Guid>(nullable: true),
                    TeacherId = table.Column<string>(nullable: true),
                    Type = table.Column<int>(nullable: false),
                    State = table.Column<int>(nullable: false),
                    GradePrevious = table.Column<decimal>(nullable: false),
                    GradeNew = table.Column<decimal>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeRectifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GradeRectifications_AcademicHistories_AcademicHistoryId",
                        column: x => x.AcademicHistoryId,
                        principalSchema: "Intranet",
                        principalTable: "AcademicHistories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRectifications_Evaluations_EvaluationId",
                        column: x => x.EvaluationId,
                        principalSchema: "Enrollment",
                        principalTable: "Evaluations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRectifications_Grades_GradeId",
                        column: x => x.GradeId,
                        principalSchema: "Intranet",
                        principalTable: "Grades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRectifications_SubstituteExams_SubstituteExamId",
                        column: x => x.SubstituteExamId,
                        principalSchema: "Intranet",
                        principalTable: "SubstituteExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GradeRectifications_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderChangeFileHistories",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    OrderChangeId = table.Column<Guid>(nullable: false),
                    FileName = table.Column<string>(nullable: true),
                    Path = table.Column<string>(nullable: true),
                    Size = table.Column<long>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderChangeFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderChangeFiles_OrderChanges_OrderChangeId",
                        column: x => x.OrderChangeId,
                        principalSchema: "EconomicManagement",
                        principalTable: "OrderChangeHistories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderChangeFiles_OrderChangeId",
                schema: "EconomicManagement",
                table: "OrderChangeFileHistories",
                column: "OrderChangeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderChanges_OrderId",
                schema: "EconomicManagement",
                table: "OrderChangeHistories",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_BeginningAnnouncementRoles_RoleId",
                schema: "Generals",
                table: "BeginningAnnouncementRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRectifications_AcademicHistoryId",
                schema: "Intranet",
                table: "GradeRectifications",
                column: "AcademicHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRectifications_EvaluationId",
                schema: "Intranet",
                table: "GradeRectifications",
                column: "EvaluationId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRectifications_GradeId",
                schema: "Intranet",
                table: "GradeRectifications",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRectifications_SubstituteExamId",
                schema: "Intranet",
                table: "GradeRectifications",
                column: "SubstituteExamId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeRectifications_TeacherId",
                schema: "Intranet",
                table: "GradeRectifications",
                column: "TeacherId");

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringAttendances_TutoringStudents_TutoringStudentTempId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutoringMessages",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringSessionStudents_TutoringStudents_TutoringStudentTempId2",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TutoringAttendances_TutoringStudents_TutoringStudentTempId",
                schema: "Tutoring",
                table: "TutoringAttendances");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutoringMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_TutoringSessionStudents_TutoringStudents_TutoringStudentTempId2",
                schema: "Tutoring",
                table: "TutoringSessionStudents");

            migrationBuilder.DropForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropTable(
                name: "OrderChangeFileHistories",
                schema: "EconomicManagement");

            migrationBuilder.DropTable(
                name: "BeginningAnnouncementRoles",
                schema: "Generals");

            migrationBuilder.DropTable(
                name: "GradeRectifications",
                schema: "Intranet");

            migrationBuilder.DropTable(
                name: "OrderChangeHistories",
                schema: "EconomicManagement");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TutorTutoringStudents",
                schema: "Tutoring",
                table: "TutorTutoringStudents");

            migrationBuilder.DropColumn(
                name: "Observation",
                schema: "EconomicManagement",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "DocumentaryProcedure",
                table: "Dependencies");

            migrationBuilder.DropColumn(
                name: "HasDisability",
                schema: "Admission",
                table: "AdmissionTypes");

            migrationBuilder.DropColumn(
                name: "MinimumScore",
                schema: "Admission",
                table: "AdmissionExams");

            migrationBuilder.AlterColumn<Guid>(
                name: "TermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentId",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringMessages",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringMessages",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<Guid>(
                name: "TutoringStudentId",
                schema: "Tutoring",
                table: "TutoringMessages",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<byte>(
                name: "Type",
                schema: "Tutoring",
                table: "TutoringCoordinators",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentTermId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AlterColumn<Guid>(
                name: "TutoringStudentStudentId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid));

            migrationBuilder.AddColumn<string>(
                name: "DeliveryObservation",
                schema: "EconomicManagement",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDelivered",
                schema: "EconomicManagement",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TutorTutoringStudents",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutorId", "TutoringStudentId", "TermId" });

            migrationBuilder.CreateTable(
                name: "OrderChanges",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderChanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderChanges_Orders_OrderId",
                        column: x => x.OrderId,
                        principalSchema: "EconomicManagement",
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderChangeFiles",
                schema: "EconomicManagement",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OrderChangeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Size = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderChangeFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderChangeFiles_OrderChanges_OrderChangeId",
                        column: x => x.OrderChangeId,
                        principalSchema: "EconomicManagement",
                        principalTable: "OrderChanges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderChangeFiles_OrderChangeId",
                schema: "EconomicManagement",
                table: "OrderChangeFiles",
                column: "OrderChangeId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderChanges_OrderId",
                schema: "EconomicManagement",
                table: "OrderChanges",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringAttendances_TutoringStudents_TutoringStudentTempId",
                schema: "Tutoring",
                table: "TutoringAttendances",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringMessages_TutoringStudents_TutoringStudentTempId1",
                schema: "Tutoring",
                table: "TutoringMessages",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutoringSessionStudents_TutoringStudents_TutoringStudentTempId2",
                schema: "Tutoring",
                table: "TutoringSessionStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TutorTutoringStudents_TutoringStudents_TutoringStudentTempId3",
                schema: "Tutoring",
                table: "TutorTutoringStudents",
                columns: new[] { "TutoringStudentStudentId", "TutoringStudentTermId" },
                principalSchema: "Tutoring",
                principalTable: "TutoringStudents",
                principalColumns: new[] { "StudentId", "TermId" },
                onDelete: ReferentialAction.Restrict);
        }
    }
}
