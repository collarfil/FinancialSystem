using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinancialSystemApp.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddNewTablesToDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanPayment_LoanRecords_LoanRecordId",
                table: "LoanPayment");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LoanPayment",
                table: "LoanPayment");

            migrationBuilder.DropColumn(
                name: "LoanPayment",
                table: "Payrolls");


            migrationBuilder.RenameTable(
                name: "LoanPayment",
                newName: "LoanPayments");

           

            migrationBuilder.RenameIndex(
                name: "IX_LoanPayment_LoanRecordId",
                table: "LoanPayments",
                newName: "IX_LoanPayments_LoanRecordId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LoanPayments",
                table: "LoanPayments",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "JournalEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalEntries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JournalEntryId = table.Column<int>(type: "int", nullable: false),
                    AccountHeadId = table.Column<int>(type: "int", nullable: false),
                    Debit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Credit = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_AccountHeads_AccountHeadId",
                        column: x => x.AccountHeadId,
                        principalTable: "AccountHeads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Transactions_JournalEntries_JournalEntryId",
                        column: x => x.JournalEntryId,
                        principalTable: "JournalEntries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AccountHeadId",
                table: "Transactions",
                column: "AccountHeadId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_JournalEntryId",
                table: "Transactions",
                column: "JournalEntryId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanPayments_LoanRecords_LoanRecordId",
                table: "LoanPayments",
                column: "LoanRecordId",
                principalTable: "LoanRecords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanPayments_LoanRecords_LoanRecordId",
                table: "LoanPayments");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "JournalEntries");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LoanPayments",
                table: "LoanPayments");

            migrationBuilder.RenameTable(
                name: "LoanPayments",
                newName: "LoanPayment");

            migrationBuilder.RenameColumn(
                name: "LoanPayment",
                table: "Payrolls",
                newName: "Tutorials");

            migrationBuilder.RenameIndex(
                name: "IX_LoanPayments_LoanRecordId",
                table: "LoanPayment",
                newName: "IX_LoanPayment_LoanRecordId");

            migrationBuilder.AddColumn<decimal>(
                name: "Loan",
                table: "Payrolls",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            

            migrationBuilder.AddPrimaryKey(
                name: "PK_LoanPayment",
                table: "LoanPayment",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanPayment_LoanRecords_LoanRecordId",
                table: "LoanPayment",
                column: "LoanRecordId",
                principalTable: "LoanRecords",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
