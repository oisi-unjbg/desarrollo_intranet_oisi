using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_11092020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "File",
                schema: "Tutoring",
                table: "TutoringAnnouncements",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "System",
                schema: "Tutoring",
                table: "TutoringAnnouncements",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AlterColumn<decimal>(
                name: "Weight",
                schema: "Intranet",
                table: "TopicConsults",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Temperature",
                schema: "Intranet",
                table: "TopicConsults",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Size",
                schema: "Intranet",
                table: "TopicConsults",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "HeartRate",
                schema: "Intranet",
                table: "TopicConsults",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "BreathingFrequency",
                schema: "Intranet",
                table: "TopicConsults",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "BloodPresure",
                schema: "Intranet",
                table: "TopicConsults",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<byte>(
                name: "System",
                schema: "Intranet",
                table: "Events",
                nullable: false,
                defaultValue: (byte)0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "File",
                schema: "Tutoring",
                table: "TutoringAnnouncements");

            migrationBuilder.DropColumn(
                name: "System",
                schema: "Tutoring",
                table: "TutoringAnnouncements");

            migrationBuilder.DropColumn(
                name: "System",
                schema: "Intranet",
                table: "Events");

            migrationBuilder.AlterColumn<int>(
                name: "Weight",
                schema: "Intranet",
                table: "TopicConsults",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AlterColumn<int>(
                name: "Temperature",
                schema: "Intranet",
                table: "TopicConsults",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AlterColumn<int>(
                name: "Size",
                schema: "Intranet",
                table: "TopicConsults",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AlterColumn<int>(
                name: "HeartRate",
                schema: "Intranet",
                table: "TopicConsults",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AlterColumn<int>(
                name: "BreathingFrequency",
                schema: "Intranet",
                table: "TopicConsults",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal));

            migrationBuilder.AlterColumn<int>(
                name: "BloodPresure",
                schema: "Intranet",
                table: "TopicConsults",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal));
        }
    }
}
