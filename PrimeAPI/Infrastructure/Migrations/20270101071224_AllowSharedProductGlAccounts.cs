using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AllowSharedProductGlAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_cogs_gl_id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_inventory_gl_id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_purchase_gl_id",
                table: "Products");

            migrationBuilder.CreateIndex(
                name: "IX_Products_cogs_gl_id",
                table: "Products",
                column: "cogs_gl_id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_inventory_gl_id",
                table: "Products",
                column: "inventory_gl_id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_purchase_gl_id",
                table: "Products",
                column: "purchase_gl_id");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_GlAccountIdsDistinct",
                table: "Products",
                sql: "([sales_gl_id] IS NULL OR [purchase_gl_id] IS NULL OR [sales_gl_id] <> [purchase_gl_id])\nAND ([sales_gl_id] IS NULL OR [inventory_gl_id] IS NULL OR [sales_gl_id] <> [inventory_gl_id])\nAND ([sales_gl_id] IS NULL OR [cogs_gl_id] IS NULL OR [sales_gl_id] <> [cogs_gl_id])\nAND ([purchase_gl_id] IS NULL OR [inventory_gl_id] IS NULL OR [purchase_gl_id] <> [inventory_gl_id])\nAND ([purchase_gl_id] IS NULL OR [cogs_gl_id] IS NULL OR [purchase_gl_id] <> [cogs_gl_id])\nAND ([inventory_gl_id] IS NULL OR [cogs_gl_id] IS NULL OR [inventory_gl_id] <> [cogs_gl_id])");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Products_cogs_gl_id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_inventory_gl_id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_purchase_gl_id",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_GlAccountIdsDistinct",
                table: "Products");

            migrationBuilder.CreateIndex(
                name: "IX_Products_cogs_gl_id",
                table: "Products",
                column: "cogs_gl_id",
                unique: true,
                filter: "[cogs_gl_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Products_inventory_gl_id",
                table: "Products",
                column: "inventory_gl_id",
                unique: true,
                filter: "[inventory_gl_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Products_purchase_gl_id",
                table: "Products",
                column: "purchase_gl_id",
                unique: true,
                filter: "[purchase_gl_id] IS NOT NULL");
        }
    }
}
