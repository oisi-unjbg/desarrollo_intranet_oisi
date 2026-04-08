using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_01052020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sections_CourseUnits_CurrentCourseUnitId",
                schema: "Enrollment",
                table: "Sections");

            migrationBuilder.DropForeignKey(
                name: "FK_VExams_Units_UnitId1",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkerLaborInformation_PrivateManagementPensionFunds_PrivateManagementPensionFundId",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropTable(
                name: "Units",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_WorkerLaborInformation_PrivateManagementPensionFundId",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropIndex(
                name: "IX_VExams_UnitId1",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropIndex(
                name: "IX_Sections_CurrentCourseUnitId",
                schema: "Enrollment",
                table: "Sections");

            migrationBuilder.DropColumn(
                name: "AfpJoiningDate",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "AfpLeavingDate",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "AfpUserCode",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "PrivateManagementPensionFundId",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "RetirementSystem",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "UnitId1",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "Content",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "CurrentCourseUnitId",
                schema: "Enrollment",
                table: "Sections");

            migrationBuilder.AddColumn<string>(
                name: "BeneficiaryStatementDescription",
                schema: "Scale",
                table: "WorkerLaborInformation",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BeneficiaryStatementFile",
                schema: "Scale",
                table: "WorkerLaborInformation",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "VirtualClasses",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "VForums",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "VExams",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ContentId",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "StudentSections",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "StudentSections",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RelationId",
                schema: "Enrollment",
                table: "StudentSections",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "StudentSections",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "StudentSections",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "EnrollmentTurnHistories",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "EnrollmentTurnHistories",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "EnrollmentTurnHistories",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "EnrollmentTurnHistories",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "CourseUnits",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "TermId",
                schema: "EconomicManagement",
                table: "Payments",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Contents",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CourseUnitId = table.Column<Guid>(nullable: false),
                    SectionId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Description = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contents_CourseUnits_CourseUnitId",
                        column: x => x.CourseUnitId,
                        principalSchema: "Enrollment",
                        principalTable: "CourseUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Contents_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WorkerRetirementSystemHistories",
                schema: "Scale",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    RetirementSystem = table.Column<byte>(nullable: false),
                    JoiningDate = table.Column<DateTime>(nullable: false),
                    LeavingDate = table.Column<DateTime>(nullable: true),
                    UserId = table.Column<string>(nullable: true),
                    Active = table.Column<bool>(nullable: false),
                    AfpUserCode = table.Column<string>(nullable: true),
                    PrivateManagementPensionFundId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkerRetirementSystemHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkerRetirementSystemHistories_PrivateManagementPensionFunds_PrivateManagementPensionFundId",
                        column: x => x.PrivateManagementPensionFundId,
                        principalSchema: "Scale",
                        principalTable: "PrivateManagementPensionFunds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WorkerRetirementSystemHistories_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Resources",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    DeletedAt = table.Column<DateTime>(nullable: true),
                    DeletedBy = table.Column<string>(nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: true),
                    CreatedBy = table.Column<string>(nullable: true),
                    UpdatedAt = table.Column<DateTime>(nullable: true),
                    UpdatedBy = table.Column<string>(nullable: true),
                    ContentId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(nullable: true),
                    Type = table.Column<byte>(nullable: false),
                    Url = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Resources_Contents_ContentId",
                        column: x => x.ContentId,
                        principalSchema: "Laurassia",
                        principalTable: "Contents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VirtualClass_ContentId",
                schema: "Laurassia",
                table: "VirtualClasses",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_VForum_ContentId",
                schema: "Laurassia",
                table: "VForums",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_VExams_ContentId",
                schema: "Laurassia",
                table: "VExams",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_ContentId",
                schema: "Laurassia",
                table: "Homeworks",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_TermId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_Contents_CourseUnitId",
                schema: "Laurassia",
                table: "Contents",
                column: "CourseUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Contents_SectionId",
                schema: "Laurassia",
                table: "Contents",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Resources_ContentId",
                schema: "Laurassia",
                table: "Resources",
                column: "ContentId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerRetirementSystemHistories_PrivateManagementPensionFundId",
                schema: "Scale",
                table: "WorkerRetirementSystemHistories",
                column: "PrivateManagementPensionFundId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkerRetirementSystemHistories_UserId",
                schema: "Scale",
                table: "WorkerRetirementSystemHistories",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Terms_TermId",
                schema: "EconomicManagement",
                table: "Payments",
                column: "TermId",
                principalSchema: "Enrollment",
                principalTable: "Terms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Homework_Contents_ContentId",
                schema: "Laurassia",
                table: "Homeworks",
                column: "ContentId",
                principalSchema: "Laurassia",
                principalTable: "Contents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VExams_Contents_ContentId",
                schema: "Laurassia",
                table: "VExams",
                column: "ContentId",
                principalSchema: "Laurassia",
                principalTable: "Contents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VForum_Contents_ContentId",
                schema: "Laurassia",
                table: "VForums",
                column: "ContentId",
                principalSchema: "Laurassia",
                principalTable: "Contents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VirtualClass_Contents_ContentId",
                schema: "Laurassia",
                table: "VirtualClasses",
                column: "ContentId",
                principalSchema: "Laurassia",
                principalTable: "Contents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Terms_TermId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Homework_Contents_ContentId",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropForeignKey(
                name: "FK_VExams_Contents_ContentId",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropForeignKey(
                name: "FK_VForum_Contents_ContentId",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropForeignKey(
                name: "FK_VirtualClass_Contents_ContentId",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropTable(
                name: "Resources",
                schema: "Laurassia");

            migrationBuilder.DropTable(
                name: "WorkerRetirementSystemHistories",
                schema: "Scale");

            migrationBuilder.DropTable(
                name: "Contents",
                schema: "Laurassia");

            migrationBuilder.DropIndex(
                name: "IX_VirtualClass_ContentId",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropIndex(
                name: "IX_VForum_ContentId",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropIndex(
                name: "IX_VExams_ContentId",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropIndex(
                name: "IX_Homework_ContentId",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropIndex(
                name: "IX_Payments_TermId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "BeneficiaryStatementDescription",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "BeneficiaryStatementFile",
                schema: "Scale",
                table: "WorkerLaborInformation");

            migrationBuilder.DropColumn(
                name: "ContentId",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropColumn(
                name: "ContentId",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "ContentId",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "ContentId",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "Description",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "StudentSections");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "StudentSections");

            migrationBuilder.DropColumn(
                name: "RelationId",
                schema: "Enrollment",
                table: "StudentSections");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "StudentSections");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "StudentSections");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Enrollment",
                table: "EnrollmentTurnHistories");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Enrollment",
                table: "EnrollmentTurnHistories");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Enrollment",
                table: "EnrollmentTurnHistories");

            migrationBuilder.DropColumn(
                name: "TermId",
                schema: "EconomicManagement",
                table: "Payments");

            migrationBuilder.AddColumn<DateTime>(
                name: "AfpJoiningDate",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "AfpLeavingDate",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AfpUserCode",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PrivateManagementPensionFundId",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "RetirementSystem",
                schema: "Scale",
                table: "WorkerLaborInformation",
                type: "tinyint",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UnitId1",
                schema: "Laurassia",
                table: "VExams",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Content",
                schema: "Laurassia",
                table: "Homeworks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "CurrentCourseUnitId",
                schema: "Enrollment",
                table: "Sections",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                schema: "Enrollment",
                table: "EnrollmentTurnHistories",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Enrollment",
                table: "CourseUnits",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 250);

            migrationBuilder.CreateTable(
                name: "Units",
                schema: "Laurassia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateBegin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateCreate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateEnd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateUpdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Hyperlink = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SectionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    State = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    UpperUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Units", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Units_Sections_SectionId",
                        column: x => x.SectionId,
                        principalSchema: "Enrollment",
                        principalTable: "Sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Units_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkerLaborInformation_PrivateManagementPensionFundId",
                schema: "Scale",
                table: "WorkerLaborInformation",
                column: "PrivateManagementPensionFundId");

            migrationBuilder.CreateIndex(
                name: "IX_VExams_UnitId1",
                schema: "Laurassia",
                table: "VExams",
                column: "UnitId1");

            migrationBuilder.CreateIndex(
                name: "IX_Sections_CurrentCourseUnitId",
                schema: "Enrollment",
                table: "Sections",
                column: "CurrentCourseUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Units_SectionId",
                schema: "Laurassia",
                table: "Units",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Units_UserId",
                schema: "Laurassia",
                table: "Units",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Sections_CourseUnits_CurrentCourseUnitId",
                schema: "Enrollment",
                table: "Sections",
                column: "CurrentCourseUnitId",
                principalSchema: "Enrollment",
                principalTable: "CourseUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VExams_Units_UnitId1",
                schema: "Laurassia",
                table: "VExams",
                column: "UnitId1",
                principalSchema: "Laurassia",
                principalTable: "Units",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkerLaborInformation_PrivateManagementPensionFunds_PrivateManagementPensionFundId",
                schema: "Scale",
                table: "WorkerLaborInformation",
                column: "PrivateManagementPensionFundId",
                principalSchema: "Scale",
                principalTable: "PrivateManagementPensionFunds",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
