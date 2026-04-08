using Microsoft.EntityFrameworkCore.Migrations;

namespace AKDEMIC.REPOSITORY.Migrations
{
    public partial class AKDEMIC_MSSQL_31082020 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AmountFlag",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "AmountInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "AmountLastValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "ConceptCodeInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "ConceptCodeLastValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DateInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DateLastValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DecimalNumberInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DecimalNumberLastValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DocumentNumberFlag",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DocumentNumberInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DocumentNumberLastValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "EntityCodeInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "EntityCodeLastValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "VoucherInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "VoucherLastValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "WholeNumberInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "WholeNumberLastValue",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                schema: "DocumentaryProcedure",
                table: "UserProcedureFiles",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AgentCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AgentCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BankConditionLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BankConditionStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CashierCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CashierCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ClientDocumentLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ClientDocumentStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ClientNameLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ClientNameStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ConceptBankCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ConceptBankCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentAccountLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CurrentAccountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DateLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DateStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DecimalPartAmountLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DecimalPartAmountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IntegerPartAmountLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IntegerPartAmountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsAmountSeparated",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SecuenceCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SecuenceCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TimeLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TimeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalAmountLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalAmountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserNameLength",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserNameStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                schema: "DocumentaryProcedure",
                table: "UserProcedureFiles");

            migrationBuilder.DropColumn(
                name: "AgentCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "AgentCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "BankConditionLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "BankConditionStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "CashierCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "CashierCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "ClientDocumentLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "ClientDocumentStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "ClientNameLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "ClientNameStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "ConceptBankCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "ConceptBankCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "CurrentAccountLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "CurrentAccountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DateLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DateStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DecimalPartAmountLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "DecimalPartAmountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "IntegerPartAmountLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "IntegerPartAmountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "IsAmountSeparated",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "SecuenceCodeLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "SecuenceCodeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "TimeLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "TimeStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "TotalAmountLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "TotalAmountStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "UserNameLength",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.DropColumn(
                name: "UserNameStartIndex",
                schema: "Admission",
                table: "EntityLoadFormats");

            migrationBuilder.AddColumn<bool>(
                name: "AmountFlag",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "AmountInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "AmountLastValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "ConceptCodeInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "ConceptCodeLastValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "DateInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "DateLastValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "DecimalNumberInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "DecimalNumberLastValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<bool>(
                name: "DocumentNumberFlag",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<byte>(
                name: "DocumentNumberInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "DocumentNumberLastValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "EntityCodeInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "EntityCodeLastValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "VoucherInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "VoucherLastValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "WholeNumberInitialValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "WholeNumberLastValue",
                schema: "Admission",
                table: "EntityLoadFormats",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);
        }
    }
}
