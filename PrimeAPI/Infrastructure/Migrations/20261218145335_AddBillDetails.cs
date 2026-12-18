using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBillDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "uoms",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uoms", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "product_uoms",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    uom_id = table.Column<int>(type: "int", nullable: false),
                    conversion_factor = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_uoms", x => x.id);
                    table.CheckConstraint("CK_product_uoms_conversion_factor", "[conversion_factor] > 0");
                    table.ForeignKey(
                        name: "FK_product_uoms_ProductMetadata_product_id",
                        column: x => x.product_id,
                        principalTable: "ProductMetadata",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_product_uoms_uoms_uom_id",
                        column: x => x.uom_id,
                        principalTable: "uoms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "bill_details",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    doc_id = table.Column<int>(type: "int", nullable: false),
                    document_type = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    product_uom_id = table.Column<int>(type: "int", nullable: false),
                    uom_id = table.Column<int>(type: "int", nullable: false),
                    tax_id = table.Column<int>(type: "int", nullable: true),
                    account_id = table.Column<int>(type: "int", nullable: true),
                    uom_quantity = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                    quantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    base_quantity = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    amount = table.Column<decimal>(type: "decimal(19,4)", precision: 19, scale: 4, nullable: false),
                    discount_rate = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    discount_amount = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                    subtotal = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                    tax_rate = table.Column<decimal>(type: "decimal(9,4)", precision: 9, scale: 4, nullable: false),
                    tax_amount = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                    subtotal_incl_tax = table.Column<decimal>(type: "decimal(19,2)", precision: 19, scale: 2, nullable: false),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    remarks = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bill_details", x => x.id);
                    table.CheckConstraint("CK_bill_details_discount_rate", "[discount_rate] >= 0 AND [discount_rate] <= 100");
                    table.CheckConstraint("CK_bill_details_quantity", "[quantity] > 0");
                    table.CheckConstraint("CK_bill_details_tax_rate", "[tax_rate] >= 0 AND [tax_rate] <= 100");
                    table.CheckConstraint("CK_bill_details_uom_quantity", "[uom_quantity] > 0");
                    table.ForeignKey(
                        name: "FK_bill_details_GlAccounts_account_id",
                        column: x => x.account_id,
                        principalTable: "GlAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bill_details_ProductMetadata_product_id",
                        column: x => x.product_id,
                        principalTable: "ProductMetadata",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bill_details_TaxTreatment_tax_id",
                        column: x => x.tax_id,
                        principalTable: "TaxTreatment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bill_details_product_uoms_product_uom_id",
                        column: x => x.product_uom_id,
                        principalTable: "product_uoms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bill_details_uoms_uom_id",
                        column: x => x.uom_id,
                        principalTable: "uoms",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_bill_details_account_id",
                table: "bill_details",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "IX_bill_details_doc_id_document_type",
                table: "bill_details",
                columns: new[] { "doc_id", "document_type" });

            migrationBuilder.CreateIndex(
                name: "IX_bill_details_product_id",
                table: "bill_details",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_bill_details_product_uom_id",
                table: "bill_details",
                column: "product_uom_id");

            migrationBuilder.CreateIndex(
                name: "IX_bill_details_tax_id",
                table: "bill_details",
                column: "tax_id");

            migrationBuilder.CreateIndex(
                name: "IX_bill_details_uom_id",
                table: "bill_details",
                column: "uom_id");

            migrationBuilder.CreateIndex(
                name: "IX_product_uoms_product_id_uom_id",
                table: "product_uoms",
                columns: new[] { "product_id", "uom_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_uoms_uom_id",
                table: "product_uoms",
                column: "uom_id");

            migrationBuilder.CreateIndex(
                name: "IX_uoms_code",
                table: "uoms",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bill_details");

            migrationBuilder.DropTable(
                name: "product_uoms");

            migrationBuilder.DropTable(
                name: "uoms");
        }
    }
}
