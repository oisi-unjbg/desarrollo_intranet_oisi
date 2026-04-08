using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_11112020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "GoBack",
                schema: "Laurassia",
                table: "VExams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "QuestionPaging",
                schema: "Laurassia",
                table: "VExams",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "RubricItems",
                type: "VARCHAR(500)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR(150)");

            migrationBuilder.AddColumn<bool>(
                name: "AppliesForAdmin",
                schema: "Enrollment",
                table: "CareerParallelCourses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AppliesForStudents",
                schema: "Enrollment",
                table: "CareerParallelCourses",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsOptional",
                schema: "Enrollment",
                table: "AcademicYearCoursePreRequisites",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoBack",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "QuestionPaging",
                schema: "Laurassia",
                table: "VExams");

            migrationBuilder.DropColumn(
                name: "AppliesForAdmin",
                schema: "Enrollment",
                table: "CareerParallelCourses");

            migrationBuilder.DropColumn(
                name: "AppliesForStudents",
                schema: "Enrollment",
                table: "CareerParallelCourses");

            migrationBuilder.DropColumn(
                name: "IsOptional",
                schema: "Enrollment",
                table: "AcademicYearCoursePreRequisites");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                schema: "Laurassia",
                table: "RubricItems",
                type: "VARCHAR(150)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "VARCHAR(500)");
        }
    }
}
