using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductMetadataProductForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM ProductMetadata
                    WHERE DATALENGTH(Code) > 100
                )
                    THROW 51021, 'Product metadata codes must be 50 characters or fewer before adding product classification foreign keys.', 1;

                IF EXISTS (
                    SELECT 1
                    FROM Products AS product
                    WHERE (product.brand_code IS NOT NULL AND NOT EXISTS (
                               SELECT 1 FROM ProductMetadata AS metadata
                               WHERE metadata.Code = product.brand_code
                           ))
                       OR (product.group_code IS NOT NULL AND NOT EXISTS (
                               SELECT 1 FROM ProductMetadata AS metadata
                               WHERE metadata.Code = product.group_code
                           ))
                       OR (product.category_code IS NOT NULL AND NOT EXISTS (
                               SELECT 1 FROM ProductMetadata AS metadata
                               WHERE metadata.Code = product.category_code
                           ))
                       OR (product.sub_group_code IS NOT NULL AND NOT EXISTS (
                               SELECT 1 FROM ProductMetadata AS metadata
                               WHERE metadata.Code = product.sub_group_code
                           ))
                )
                    THROW 51020, 'Existing product classification codes must match ProductMetadata codes before adding foreign keys.', 1;
                """);

            migrationBuilder.DropIndex(
                name: "IX_ProductMetadata_Code",
                table: "ProductMetadata");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "ProductMetadata",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_ProductMetadata_Code",
                table: "ProductMetadata",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_Products_brand_code",
                table: "Products",
                column: "brand_code");

            migrationBuilder.CreateIndex(
                name: "IX_Products_category_code",
                table: "Products",
                column: "category_code");

            migrationBuilder.CreateIndex(
                name: "IX_Products_group_code",
                table: "Products",
                column: "group_code");

            migrationBuilder.CreateIndex(
                name: "IX_Products_sub_group_code",
                table: "Products",
                column: "sub_group_code");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_ProductMetadata_brand_code",
                table: "Products",
                column: "brand_code",
                principalTable: "ProductMetadata",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_ProductMetadata_category_code",
                table: "Products",
                column: "category_code",
                principalTable: "ProductMetadata",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_ProductMetadata_group_code",
                table: "Products",
                column: "group_code",
                principalTable: "ProductMetadata",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_ProductMetadata_sub_group_code",
                table: "Products",
                column: "sub_group_code",
                principalTable: "ProductMetadata",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_ProductMetadata_brand_code",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_ProductMetadata_category_code",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_ProductMetadata_group_code",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_ProductMetadata_sub_group_code",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_brand_code",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_category_code",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_group_code",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_sub_group_code",
                table: "Products");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_ProductMetadata_Code",
                table: "ProductMetadata");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "ProductMetadata",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_ProductMetadata_Code",
                table: "ProductMetadata",
                column: "Code",
                unique: true);
        }
    }
}
