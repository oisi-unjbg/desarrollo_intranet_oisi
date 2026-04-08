using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_04122020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "Date_Create",
            //    schema: "Laurassia",
            //    table: "Wikis");

            //migrationBuilder.DropColumn(
            //    name: "CreatedDate",
            //    schema: "Laurassia",
            //    table: "VQuestions");

            //migrationBuilder.DropColumn(
            //    name: "LastUpdate",
            //    schema: "Laurassia",
            //    table: "VExamDetails");

            //migrationBuilder.DropColumn(
            //    name: "DateCreate",
            //    schema: "Laurassia",
            //    table: "Readings");

            //migrationBuilder.DropColumn(
            //    name: "DateUpdate",
            //    schema: "Laurassia",
            //    table: "Readings");

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "CreatedAt",
            //    schema: "Laurassia",
            //    table: "Wikis",
            //    nullable: true);

            migrationBuilder.RenameColumn(
                name: "Date_Create",
                schema: "Laurassia",
                table: "Wikis",
                newName: "CreatedAt");

            //

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Wikis",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Wikis",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Wikis",
                nullable: true);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "CreatedAt",
            //    schema: "Laurassia",
            //    table: "VQuestions",
            //    nullable: true);

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                schema: "Laurassia",
                table: "VQuestions",
                newName: "CreatedAt");

            //

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VMessageGroups",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VMessageGroups",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VMessageGroups",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VMessageGroups",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClassStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClassStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClassStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClassStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClassRecordings",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClasses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClasses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClasses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClasses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClassDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClassDetails",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClassDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClassDetails",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClassCredentials",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClassCredentials",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClassCredentials",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClassCredentials",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VGroupUsers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VGroupUsers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VGroupUsers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VGroupUsers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VGroups",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VGroups",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VGroups",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VGroups",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VGroupFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VGroupFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VGroupFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VGroupFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VForums",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VForums",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VForums",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VForums",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VForumChildren",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VForumChildren",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VForumChildren",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VForumChildren",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VExamStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VExamStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VExamStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VExamStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VExams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VExams",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VExams",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VExams",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Start",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "End",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VExamDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VExamDetails",
                nullable: true);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "UpdatedAt",
            //    schema: "Laurassia",
            //    table: "VExamDetails",
            //    nullable: true);

            migrationBuilder.RenameColumn(
                name: "LastUpdate",
                schema: "Laurassia",
                table: "VExamDetails",
                newName: "UpdatedAt");

            //

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VExamDetails",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Variables",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Variables",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Variables",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Variables",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SupervisorCareers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SupervisorCareers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SupervisorCareers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SupervisorCareers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SubQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SubQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SubQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SubQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SubInputs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SubInputs",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SubInputs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SubInputs",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SubImages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SubImages",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SubImages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SubImages",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SectionSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SectionSchedules",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SectionSchedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SectionSchedules",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SectionAnnouncements",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Schedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Schedules",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Schedules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Schedules",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "RubricItemStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "RubricItemStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "RubricItemStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "RubricItemStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "RubricItems",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "RubricItems",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "RubricItems",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "RubricItems",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "RubricItemDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "RubricItemDetails",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "RubricItemDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "RubricItemDetails",
                nullable: true);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "CreatedAt",
            //    schema: "Laurassia",
            //    table: "Readings",
            //    nullable: true);

            migrationBuilder.RenameColumn(
                name: "DateCreate",
                schema: "Laurassia",
                table: "Readings",
                newName: "CreatedAt");

            //

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Readings",
                nullable: true);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "UpdatedAt",
            //    schema: "Laurassia",
            //    table: "Readings",
            //    nullable: true);

            migrationBuilder.RenameColumn(
                name: "DateUpdate",
                schema: "Laurassia",
                table: "Readings",
                newName: "UpdatedAt");

            //

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Readings",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "QualificationLogs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "QualificationLogs",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "QualificationLogs",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "QualificationLogs",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Numbers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Numbers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Numbers",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Numbers",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "News",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "News",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "News",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "News",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Messages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Messages",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Messages",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Messages",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Manuals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Manuals",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Manuals",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Manuals",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Logins",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Logins",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Logins",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Logins",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "LoginDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "LoginDetails",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "LoginDetails",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "LoginDetails",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FileUrl",
                schema: "Laurassia",
                table: "HomeworkStudents",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "VARCHAR(200)",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "HomeworkStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "HomeworkStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "HomeworkStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "HomeworkStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "HomeworkStudentFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "HomeworkStudentFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "HomeworkStudentFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "HomeworkStudentFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Homeworks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "HomeworkFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "HomeworkFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "HomeworkFiles",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "HomeworkFiles",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "GroupChoices",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "GroupChoices",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "GroupChoices",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "GroupChoices",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "FrequentQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "FrequentQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "FrequentQuestions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "FrequentQuestions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "ExamSegments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "ExamSegments",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "ExamSegments",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "ExamSegments",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "ExamResolutions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "ExamResolutions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "ExamResolutions",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "ExamResolutions",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "EvaCourses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "EvaCourses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "EvaCourses",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "EvaCourses",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjects",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjects",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjects",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "EvaCourseModules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "EvaCourseModules",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "EvaCourseModules",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "EvaCourseModules",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Elements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Elements",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Elements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Elements",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "CourseGuides",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "CourseGuides",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "CourseGuides",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "CourseGuides",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "ConsultTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "ConsultTypes",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "ConsultTypes",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "ConsultTypes",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Consults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Consults",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Consults",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Consults",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Choices",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Choices",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Choices",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Choices",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Chats",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Chats",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Chats",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Chats",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Calendars",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Calendars",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Calendars",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Calendars",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Calculateds",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Calculateds",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Calculateds",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Calculateds",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "CalculatedAlternatives",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Alternatives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Alternatives",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Alternatives",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Alternatives",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "OtherQualificationStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "OtherQualificationStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "OtherQualificationStudents",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "OtherQualificationStudents",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "OtherQualifications",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "OtherQualifications",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "OtherQualifications",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "OtherQualifications",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "FrequentQuestionLinks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "FrequentQuestionLinks",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "FrequentQuestionLinks",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UpdatedBy",
                table: "FrequentQuestionLinks",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropColumn(
            //    name: "CreatedAt",
            //    schema: "Laurassia",
            //    table: "Wikis");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Wikis",
                newName: "Date_Create");

            //

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Wikis");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Wikis");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Wikis");

            //migrationBuilder.DropColumn(
            //    name: "CreatedAt",
            //    schema: "Laurassia",
            //    table: "VQuestions");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VQuestions",
                newName: "CreatedDate");

            //

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VQuestions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VQuestions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VQuestions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VMessageGroups");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VMessageGroups");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VMessageGroups");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VMessageGroups");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClassStudents");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClassStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClassStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClassStudents");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClassRecordings");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClassRecordings");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClassRecordings");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClassRecordings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClasses");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClassDetails");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClassDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClassDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClassDetails");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VirtualClassCredentials");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VirtualClassCredentials");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VirtualClassCredentials");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VirtualClassCredentials");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VGroupUsers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VGroupUsers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VGroupUsers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VGroupUsers");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VGroups");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VGroups");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VGroups");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VGroups");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VGroupFiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VGroupFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VGroupFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VGroupFiles");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VForums");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VForumChildren");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VForumChildren");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VForumChildren");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VForumChildren");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VExamStudents");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VExamFeedbacks");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VExamFeedbacks");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VExamFeedbacks");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VExamFeedbacks");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "VExamDetails");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "VExamDetails");

            //migrationBuilder.DropColumn(
            //    name: "UpdatedAt",
            //    schema: "Laurassia",
            //    table: "VExamDetails");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "VExamDetails",
                newName: "LastUpdate");

            //

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "VExamDetails");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Variables");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Variables");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Variables");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Variables");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SupervisorCareers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SupervisorCareers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SupervisorCareers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SupervisorCareers");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SubQuestions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SubQuestions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SubQuestions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SubQuestions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SubInputs");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SubInputs");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SubInputs");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SubInputs");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SubImages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SubImages");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SubImages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SubImages");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SectionSchedules");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SectionSchedules");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SectionSchedules");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SectionSchedules");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "SectionAnnouncements");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "SectionAnnouncements");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "SectionAnnouncements");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "SectionAnnouncements");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Schedules");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "RubricItemStudents");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "RubricItems");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "RubricItems");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "RubricItems");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "RubricItems");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "RubricItemDetails");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "RubricItemDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "RubricItemDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "RubricItemDetails");

            //migrationBuilder.DropColumn(
            //    name: "CreatedAt",
            //    schema: "Laurassia",
            //    table: "Readings");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Readings",
                newName: "DateCreate");

            //

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Readings");

            //migrationBuilder.DropColumn(
            //    name: "UpdatedAt",
            //    schema: "Laurassia",
            //    table: "Readings");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Readings",
                newName: "DateUpdate");

            //

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Readings");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "QualificationLogs");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "QualificationLogs");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "QualificationLogs");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "QualificationLogs");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Numbers");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Numbers");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Numbers");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Numbers");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "News");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "News");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "News");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "News");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Manuals");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Manuals");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Manuals");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Manuals");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Logins");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Logins");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Logins");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Logins");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "LoginDetails");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "LoginDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "LoginDetails");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "LoginDetails");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "HomeworkStudents");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "HomeworkStudentFiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "HomeworkStudentFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "HomeworkStudentFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "HomeworkStudentFiles");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Homeworks");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "HomeworkFiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "HomeworkFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "HomeworkFiles");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "HomeworkFiles");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "GroupChoices");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "GroupChoices");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "GroupChoices");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "GroupChoices");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "FrequentQuestions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "FrequentQuestions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "FrequentQuestions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "FrequentQuestions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "ExamSegments");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "ExamSegments");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "ExamSegments");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "ExamSegments");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "ExamResolutions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "ExamResolutions");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "ExamResolutions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "ExamResolutions");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "EvaCourses");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "EvaCourses");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "EvaCourses");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "EvaCourses");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjects");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjects");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjects");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjects");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "EvaCourseModuleSubjectNotes");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "EvaCourseModules");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "EvaCourseModules");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "EvaCourseModules");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "EvaCourseModules");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Elements");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Elements");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Elements");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Elements");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "CourseGuides");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "CourseGuides");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "CourseGuides");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "CourseGuides");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "ConsultTypes");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "ConsultTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "ConsultTypes");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "ConsultTypes");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Consults");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Consults");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Consults");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Consults");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Choices");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Choices");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Choices");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Choices");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Chats");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Chats");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Chats");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Chats");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Calendars");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Calendars");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Calendars");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Calendars");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Calculateds");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Calculateds");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Calculateds");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Calculateds");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "CalculatedAlternatives");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "CalculatedAlternatives");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "CalculatedAlternatives");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "CalculatedAlternatives");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                schema: "Laurassia",
                table: "Alternatives");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                schema: "Laurassia",
                table: "Alternatives");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                schema: "Laurassia",
                table: "Alternatives");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                schema: "Laurassia",
                table: "Alternatives");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "OtherQualificationStudents");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "OtherQualificationStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "OtherQualificationStudents");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "OtherQualificationStudents");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "OtherQualifications");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "OtherQualifications");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "OtherQualifications");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "OtherQualifications");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "FrequentQuestionLinks");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "FrequentQuestionLinks");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "FrequentQuestionLinks");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "FrequentQuestionLinks");

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "Date_Create",
            //    schema: "Laurassia",
            //    table: "Wikis",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "CreatedDate",
            //    schema: "Laurassia",
            //    table: "VQuestions",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Start",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "End",
                schema: "Laurassia",
                table: "VExamFeedbacks",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldNullable: true);

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "LastUpdate",
            //    schema: "Laurassia",
            //    table: "VExamDetails",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "DateCreate",
            //    schema: "Laurassia",
            //    table: "Readings",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            //migrationBuilder.AddColumn<DateTime>(
            //    name: "DateUpdate",
            //    schema: "Laurassia",
            //    table: "Readings",
            //    type: "datetime2",
            //    nullable: false,
            //    defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<string>(
                name: "FileUrl",
                schema: "Laurassia",
                table: "HomeworkStudents",
                type: "VARCHAR(200)",
                nullable: true,
                oldClrType: typeof(string),
                oldNullable: true);
        }
    }
}
