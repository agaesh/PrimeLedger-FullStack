using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()"),
                    product_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    group_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    brand_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    sub_group_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    uom = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    is_inventory = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_service = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_assembly = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_package = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_deposit = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_taxable = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    tax_code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    selling_price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    cost_price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    is_active = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    sales_gl_id = table.Column<int>(type: "int", nullable: true),
                    purchase_gl_id = table.Column<int>(type: "int", nullable: true),
                    inventory_gl_id = table.Column<int>(type: "int", nullable: true),
                    cogs_gl_id = table.Column<int>(type: "int", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.id);
                    table.ForeignKey(
                        name: "FK_Products_GlAccounts_cogs_gl_id",
                        column: x => x.cogs_gl_id,
                        principalTable: "GlAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Products_GlAccounts_inventory_gl_id",
                        column: x => x.inventory_gl_id,
                        principalTable: "GlAccounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_cogs_gl_id",
                table: "Products",
                column: "cogs_gl_id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_inventory_gl_id",
                table: "Products",
                column: "inventory_gl_id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_product_code",
                table: "Products",
                column: "product_code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
