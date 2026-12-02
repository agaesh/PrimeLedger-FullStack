using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class createdebtorcreditor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "creditors",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    creditor_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    creditor_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    creditor_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    relationship_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    contact_person = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    contact_no = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    telephone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    website = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    tin_no = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    registration_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    registration_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    sst_registration_no = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    msic_code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    business_activity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    address_line_1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    address_line_2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    address_line_3 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    postcode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    city = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    state = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    currency_code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    payment_term_days = table.Column<int>(type: "int", nullable: false),
                    ap_control_account_id = table.Column<int>(type: "int", nullable: false),
                    bank_name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    bank_account_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    bank_account_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    bank_code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    swift_code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    updated_by = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_creditors", x => x.id);
                    table.ForeignKey(
                        name: "FK_creditors_GlAccounts_ap_control_account_id",
                        column: x => x.ap_control_account_id,
                        principalTable: "GlAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "debtors",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    debtor_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    debtor_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    debtor_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    relationship_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    contact_person = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    contact_no = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    telephone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    website = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    tin_no = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    registration_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    registration_no = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    sst_registration_no = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    msic_code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    business_activity = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    address_line_1 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    address_line_2 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    address_line_3 = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    postcode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    city = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    state = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    currency_code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    credit_limit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    credit_term_days = table.Column<int>(type: "int", nullable: false),
                    ar_control_account_id = table.Column<int>(type: "int", nullable: false),
                    is_credit_allowed = table.Column<bool>(type: "bit", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_by = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    updated_by = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_debtors", x => x.id);
                    table.ForeignKey(
                        name: "FK_debtors_GlAccounts_ar_control_account_id",
                        column: x => x.ar_control_account_id,
                        principalTable: "GlAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_creditors_ap_control_account_id",
                table: "creditors",
                column: "ap_control_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_creditors_creditor_code",
                table: "creditors",
                column: "creditor_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_debtors_ar_control_account_id",
                table: "debtors",
                column: "ar_control_account_id");

            migrationBuilder.CreateIndex(
                name: "IX_debtors_debtor_code",
                table: "debtors",
                column: "debtor_code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "creditors");

            migrationBuilder.DropTable(
                name: "debtors");
        }
    }
}
