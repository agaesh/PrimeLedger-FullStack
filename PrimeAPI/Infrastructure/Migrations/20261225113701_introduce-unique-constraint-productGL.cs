using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class introduceuniqueconstraintproductGL : Migration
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
        }
    }
}
