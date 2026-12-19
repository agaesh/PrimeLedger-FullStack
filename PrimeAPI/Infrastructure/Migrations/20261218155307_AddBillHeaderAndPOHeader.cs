using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBillHeaderAndPOHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [dbo].[bill_details])
                    THROW 51000, 'Cannot create bill headers while bill_details contains legacy rows. Backfill mapped headers and source references before applying this migration.', 1;
                """);

            migrationBuilder.DropCheckConstraint(
                name: "CK_bill_details_quantity",
                table: "bill_details");

            migrationBuilder.DropCheckConstraint(
                name: "CK_bill_details_uom_quantity",
                table: "bill_details");

            migrationBuilder.DropCheckConstraint(
                name: "CK_bill_details_discount_rate",
                table: "bill_details");

            migrationBuilder.DropCheckConstraint(
                name: "CK_bill_details_tax_rate",
                table: "bill_details");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bill_details_quantity",
                table: "bill_details",
                sql: "[quantity] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bill_details_uom_quantity",
                table: "bill_details",
                sql: "[uom_quantity] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bill_details_discount_rate",
                table: "bill_details",
                sql: "[discount_rate] >= 0 AND [discount_rate] <= 100");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bill_details_tax_rate",
                table: "bill_details",
                sql: "[tax_rate] >= 0 AND [tax_rate] <= 100");

            migrationBuilder.RenameIndex(
                name: "IX_bill_details_product_uom_id",
                table: "bill_details",
                newName: "ix_bill_details_product_uom_id");

            migrationBuilder.RenameIndex(
                name: "IX_bill_details_product_id",
                table: "bill_details",
                newName: "ix_bill_details_product_id");

            migrationBuilder.RenameIndex(
                name: "IX_bill_details_doc_id_document_type",
                table: "bill_details",
                newName: "ix_bill_details_doc_id_document_type");

            migrationBuilder.AlterColumn<decimal>(
                name: "tax_amount",
                table: "bill_details",
                type: "decimal(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(19,2)",
                oldPrecision: 19,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "subtotal_incl_tax",
                table: "bill_details",
                type: "decimal(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(19,2)",
                oldPrecision: 19,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "subtotal",
                table: "bill_details",
                type: "decimal(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(19,2)",
                oldPrecision: 19,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "discount_amount",
                table: "bill_details",
                type: "decimal(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(19,2)",
                oldPrecision: 19,
                oldScale: 2);

            migrationBuilder.AddColumn<int>(
                name: "ref_detail_id",
                table: "bill_details",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ref_type",
                table: "bill_details",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "ak_bill_details_id_doc_id_document_type",
                table: "bill_details",
                columns: new[] { "id", "doc_id", "document_type" });

            migrationBuilder.CreateTable(
                name: "bill_header",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    document_number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    document_type = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    document_date = table.Column<DateTime>(type: "date", nullable: false),
                    due_date = table.Column<DateTime>(type: "date", nullable: true),
                    contact_id = table.Column<int>(type: "int", nullable: false),
                    reference_number = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    currency_code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    exchange_rate = table.Column<decimal>(type: "decimal(19,6)", precision: 19, scale: 6, nullable: false),
                    line_amount_types = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    total_discount = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    total_tax = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    total_amount = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bill_header", x => x.id);
                    table.UniqueConstraint("ak_bill_header_id_document_type", x => new { x.id, x.document_type });
                    table.CheckConstraint("ck_bill_header_contact_id", "[contact_id] > 0");
                    table.CheckConstraint("ck_bill_header_due_date", "[due_date] IS NULL OR [due_date] >= [document_date]");
                    table.CheckConstraint("ck_bill_header_exchange_rate", "[exchange_rate] > 0");
                });

            migrationBuilder.CreateTable(
                name: "purchase_order_header",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    bill_header_id = table.Column<int>(type: "int", nullable: false),
                    document_type = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    expected_delivery_date = table.Column<DateTime>(type: "date", nullable: true),
                    expected_arrival_date = table.Column<DateTime>(type: "date", nullable: true),
                    delivery_address = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    attention_to = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    telephone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    delivery_instructions = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_order_header", x => x.id);
                    table.CheckConstraint("ck_purchase_order_header_document_type", "[document_type] = 'PO'");
                    table.ForeignKey(
                        name: "fk_purchase_order_header_bill_header",
                        columns: x => new { x.bill_header_id, x.document_type },
                        principalTable: "bill_header",
                        principalColumns: new[] { "id", "document_type" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_bill_details_ref_detail_id_ref_id_ref_type",
                table: "bill_details",
                columns: new[] { "ref_detail_id", "ref_id", "ref_type" });

            migrationBuilder.CreateIndex(
                name: "ix_bill_details_ref_id_ref_type",
                table: "bill_details",
                columns: new[] { "ref_id", "ref_type" });

            migrationBuilder.AddCheckConstraint(
                name: "ck_bill_details_ref_detail_requires_document",
                table: "bill_details",
                sql: "[ref_detail_id] IS NULL OR ([ref_id] IS NOT NULL AND [ref_type] IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bill_details_reference_not_same_type",
                table: "bill_details",
                sql: "[ref_type] IS NULL OR [document_type] <> [ref_type]");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bill_details_reference_pair",
                table: "bill_details",
                sql: "([ref_id] IS NULL AND [ref_type] IS NULL) OR ([ref_id] IS NOT NULL AND [ref_type] IS NOT NULL)");

            migrationBuilder.CreateIndex(
                name: "ux_bill_header_document_number",
                table: "bill_header",
                column: "document_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_purchase_order_header_bill_header_id_document_type",
                table: "purchase_order_header",
                columns: new[] { "bill_header_id", "document_type" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_bill_details_bill_header",
                table: "bill_details",
                columns: new[] { "doc_id", "document_type" },
                principalTable: "bill_header",
                principalColumns: new[] { "id", "document_type" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bill_details_source_detail",
                table: "bill_details",
                columns: new[] { "ref_detail_id", "ref_id", "ref_type" },
                principalTable: "bill_details",
                principalColumns: new[] { "id", "doc_id", "document_type" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bill_details_source_document",
                table: "bill_details",
                columns: new[] { "ref_id", "ref_type" },
                principalTable: "bill_header",
                principalColumns: new[] { "id", "document_type" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bill_details_bill_header",
                table: "bill_details");

            migrationBuilder.DropForeignKey(
                name: "fk_bill_details_source_detail",
                table: "bill_details");

            migrationBuilder.DropForeignKey(
                name: "fk_bill_details_source_document",
                table: "bill_details");

            migrationBuilder.DropTable(
                name: "purchase_order_header");

            migrationBuilder.DropTable(
                name: "bill_header");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_bill_details_id_doc_id_document_type",
                table: "bill_details");

            migrationBuilder.DropIndex(
                name: "ix_bill_details_ref_detail_id_ref_id_ref_type",
                table: "bill_details");

            migrationBuilder.DropIndex(
                name: "ix_bill_details_ref_id_ref_type",
                table: "bill_details");

            migrationBuilder.AlterColumn<string>(
                name: "ref_type",
                table: "bill_details",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.DropCheckConstraint(
                name: "ck_bill_details_ref_detail_requires_document",
                table: "bill_details");

            migrationBuilder.DropCheckConstraint(
                name: "ck_bill_details_reference_not_same_type",
                table: "bill_details");

            migrationBuilder.DropCheckConstraint(
                name: "ck_bill_details_reference_pair",
                table: "bill_details");

            migrationBuilder.DropColumn(
                name: "ref_detail_id",
                table: "bill_details");

            migrationBuilder.RenameIndex(
                name: "ix_bill_details_product_uom_id",
                table: "bill_details",
                newName: "IX_bill_details_product_uom_id");

            migrationBuilder.RenameIndex(
                name: "ix_bill_details_product_id",
                table: "bill_details",
                newName: "IX_bill_details_product_id");

            migrationBuilder.RenameIndex(
                name: "ix_bill_details_doc_id_document_type",
                table: "bill_details",
                newName: "IX_bill_details_doc_id_document_type");

            migrationBuilder.AlterColumn<decimal>(
                name: "tax_amount",
                table: "bill_details",
                type: "decimal(19,2)",
                precision: 19,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(19,4)",
                oldPrecision: 19,
                oldScale: 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "subtotal_incl_tax",
                table: "bill_details",
                type: "decimal(19,2)",
                precision: 19,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(19,4)",
                oldPrecision: 19,
                oldScale: 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "subtotal",
                table: "bill_details",
                type: "decimal(19,2)",
                precision: 19,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(19,4)",
                oldPrecision: 19,
                oldScale: 4);

            migrationBuilder.AlterColumn<decimal>(
                name: "discount_amount",
                table: "bill_details",
                type: "decimal(19,2)",
                precision: 19,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(19,4)",
                oldPrecision: 19,
                oldScale: 4);
        }
    }
}
