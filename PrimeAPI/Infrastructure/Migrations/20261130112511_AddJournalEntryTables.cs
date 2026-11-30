using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddJournalEntryTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JournalEntries",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    entry_number = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "DRAFT"),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    posted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    reversal_journal_voucher_id = table.Column<int>(type: "int", nullable: true),
                    reversed_journal_voucher_id = table.Column<int>(type: "int", nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalEntries", x => x.id);
                    table.ForeignKey(
                        name: "FK_JournalEntries_JournalEntries_reversal_journal_voucher_id",
                        column: x => x.reversal_journal_voucher_id,
                        principalTable: "JournalEntries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JournalEntries_JournalEntries_reversed_journal_voucher_id",
                        column: x => x.reversed_journal_voucher_id,
                        principalTable: "JournalEntries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "JournalEntryLine",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    journal_entry_id = table.Column<int>(type: "int", nullable: false),
                    account_id = table.Column<int>(type: "int", nullable: false),
                    reference_type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    reference_id = table.Column<int>(type: "int", nullable: true),
                    debit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    credit = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalEntryLine", x => x.id);
                    table.CheckConstraint("CK_JournalEntryLine_OneSidedAmount", "([debit] >= 0 AND [credit] >= 0) AND (([debit] > 0 AND [credit] = 0) OR ([credit] > 0 AND [debit] = 0))");
                    table.ForeignKey(
                        name: "FK_JournalEntryLine_GlAccounts_account_id",
                        column: x => x.account_id,
                        principalTable: "GlAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_JournalEntryLine_JournalEntries_journal_entry_id",
                        column: x => x.journal_entry_id,
                        principalTable: "JournalEntries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JournalVoucherAudits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JournalEntryId = table.Column<int>(type: "int", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    OccurredAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    ActorId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Details = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JournalVoucherAudits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JournalVoucherAudits_JournalEntries_JournalEntryId",
                        column: x => x.JournalEntryId,
                        principalTable: "JournalEntries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_entry_number",
                table: "JournalEntries",
                column: "entry_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_reversal_journal_voucher_id",
                table: "JournalEntries",
                column: "reversal_journal_voucher_id",
                unique: true,
                filter: "[reversal_journal_voucher_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntries_reversed_journal_voucher_id",
                table: "JournalEntries",
                column: "reversed_journal_voucher_id",
                unique: true,
                filter: "[reversed_journal_voucher_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryLine_account_id",
                table: "JournalEntryLine",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_JournalEntryLine_journal_entry_id",
                table: "JournalEntryLine",
                column: "journal_entry_id");

            migrationBuilder.CreateIndex(
                name: "IX_JournalVoucherAudits_JournalEntryId",
                table: "JournalVoucherAudits",
                column: "JournalEntryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JournalEntryLine");

            migrationBuilder.DropTable(
                name: "JournalVoucherAudits");

            migrationBuilder.DropTable(
                name: "JournalEntries");
        }
    }
}
