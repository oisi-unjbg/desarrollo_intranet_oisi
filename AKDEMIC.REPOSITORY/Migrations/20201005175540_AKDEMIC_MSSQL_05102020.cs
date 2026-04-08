using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_05102020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeletedBy",
                schema: "Intranet",
                table: "DeanFaculties",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "AppearsIn",
                schema: "Generals",
                table: "BeginningAnnouncements",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "FileUrl",
                schema: "Generals",
                table: "BeginningAnnouncements",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                schema: "Generals",
                table: "BeginningAnnouncements",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                schema: "Generals",
                table: "BeginningAnnouncements",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<string>(
                name: "YouTubeUrl",
                schema: "Generals",
                table: "BeginningAnnouncements",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "DeletedBy",
                schema: "Intranet",
                table: "DeanFaculties");

            migrationBuilder.DropColumn(
                name: "AppearsIn",
                schema: "Generals",
                table: "BeginningAnnouncements");

            migrationBuilder.DropColumn(
                name: "FileUrl",
                schema: "Generals",
                table: "BeginningAnnouncements");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                schema: "Generals",
                table: "BeginningAnnouncements");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "Generals",
                table: "BeginningAnnouncements");

            migrationBuilder.DropColumn(
                name: "YouTubeUrl",
                schema: "Generals",
                table: "BeginningAnnouncements");
        }
    }
}
