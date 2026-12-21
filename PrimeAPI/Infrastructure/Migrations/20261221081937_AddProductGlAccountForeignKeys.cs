using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductGlAccountForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Products_purchase_gl_id",
                table: "Products",
                column: "purchase_gl_id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_sales_gl_id",
                table: "Products",
                column: "sales_gl_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_GlAccounts_purchase_gl_id",
                table: "Products",
                column: "purchase_gl_id",
                principalTable: "GlAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_GlAccounts_sales_gl_id",
                table: "Products",
                column: "sales_gl_id",
                principalTable: "GlAccounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_GlAccounts_purchase_gl_id",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_GlAccounts_sales_gl_id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_purchase_gl_id",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_sales_gl_id",
                table: "Products");
        }
    }
}
