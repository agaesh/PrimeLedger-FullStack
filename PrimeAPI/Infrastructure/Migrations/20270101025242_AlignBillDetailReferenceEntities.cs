using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AlignBillDetailReferenceEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bill_details_ProductMetadata_product_id",
                table: "bill_details");

            migrationBuilder.DropForeignKey(
                name: "FK_bill_details_uoms_uom_id",
                table: "bill_details");

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM uoms AS old_uom
                    INNER JOIN ProductMetadata AS existing_metadata
                        ON existing_metadata.Code = old_uom.code
                    WHERE existing_metadata.[type] <> N'UOM'
                )
                    THROW 51000, 'A UOM code conflicts with non-UOM product metadata.', 1;

                INSERT INTO ProductMetadata
                    (Code, Description, [type], status, isDeleted, created_at)
                SELECT old_uom.code,
                       old_uom.name,
                       N'UOM',
                       CASE WHEN old_uom.is_active = 1 THEN N'ACTIVE' ELSE N'INACTIVE' END,
                       0,
                       old_uom.created_at
                FROM uoms AS old_uom
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM ProductMetadata AS existing_metadata
                    WHERE existing_metadata.Code = old_uom.code
                );

                IF EXISTS (
                    SELECT 1
                    FROM bill_details AS detail
                    LEFT JOIN ProductMetadata AS old_product
                        ON old_product.Id = detail.product_id
                    LEFT JOIN Products AS product
                        ON product.product_code = old_product.Code
                    WHERE old_product.Id IS NULL OR product.id IS NULL
                )
                    THROW 51001, 'Bill details must map to existing Products by product code before migration.', 1;

                IF EXISTS (
                    SELECT 1
                    FROM bill_details AS detail
                    LEFT JOIN uoms AS old_uom ON old_uom.id = detail.uom_id
                    LEFT JOIN ProductMetadata AS metadata
                        ON metadata.Code = old_uom.code AND metadata.[type] = N'UOM'
                    WHERE old_uom.id IS NULL OR metadata.Id IS NULL
                )
                    THROW 51002, 'Bill detail UOMs must map to UOM metadata by code before migration.', 1;

                UPDATE detail
                SET product_id = product.id
                FROM bill_details AS detail
                INNER JOIN ProductMetadata AS old_product
                    ON old_product.Id = detail.product_id
                INNER JOIN Products AS product
                    ON product.product_code = old_product.Code;

                UPDATE detail
                SET uom_id = metadata.Id
                FROM bill_details AS detail
                INNER JOIN uoms AS old_uom ON old_uom.id = detail.uom_id
                INNER JOIN ProductMetadata AS metadata
                    ON metadata.Code = old_uom.code AND metadata.[type] = N'UOM';
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_bill_details_ProductMetadata_uom_id",
                table: "bill_details",
                column: "uom_id",
                principalTable: "ProductMetadata",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_bill_details_Products_product_id",
                table: "bill_details",
                column: "product_id",
                principalTable: "Products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bill_details_ProductMetadata_uom_id",
                table: "bill_details");

            migrationBuilder.DropForeignKey(
                name: "FK_bill_details_Products_product_id",
                table: "bill_details");

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM bill_details AS detail
                    LEFT JOIN Products AS product ON product.id = detail.product_id
                    LEFT JOIN ProductMetadata AS metadata
                        ON metadata.Code = product.product_code
                    WHERE product.id IS NULL OR metadata.Id IS NULL
                )
                    THROW 51003, 'Bill detail products cannot be restored to ProductMetadata by code.', 1;

                IF EXISTS (
                    SELECT 1
                    FROM ProductMetadata AS metadata
                    INNER JOIN ProductMetadata AS conflicting_metadata
                        ON conflicting_metadata.Code = metadata.Code
                       AND conflicting_metadata.Id <> metadata.Id
                       AND conflicting_metadata.[type] <> N'UOM'
                    WHERE metadata.[type] = N'UOM'
                )
                    THROW 51004, 'A UOM code conflicts with non-UOM product metadata.', 1;

                INSERT INTO uoms (code, name, is_active, created_at)
                SELECT metadata.Code,
                       metadata.Description,
                       CASE WHEN metadata.status = N'ACTIVE' THEN 1 ELSE 0 END,
                       metadata.created_at
                FROM ProductMetadata AS metadata
                WHERE metadata.[type] = N'UOM'
                  AND NOT EXISTS (
                      SELECT 1 FROM uoms AS existing_uom
                      WHERE existing_uom.code = metadata.Code
                  );

                IF EXISTS (
                    SELECT 1
                    FROM bill_details AS detail
                    LEFT JOIN ProductMetadata AS metadata
                        ON metadata.Id = detail.uom_id AND metadata.[type] = N'UOM'
                    LEFT JOIN uoms AS old_uom ON old_uom.code = metadata.Code
                    WHERE metadata.Id IS NULL OR old_uom.id IS NULL
                )
                    THROW 51005, 'Bill detail UOMs cannot be restored to the legacy UOM table.', 1;

                UPDATE detail
                SET product_id = metadata.Id
                FROM bill_details AS detail
                INNER JOIN Products AS product ON product.id = detail.product_id
                INNER JOIN ProductMetadata AS metadata
                    ON metadata.Code = product.product_code;

                UPDATE detail
                SET uom_id = old_uom.id
                FROM bill_details AS detail
                INNER JOIN ProductMetadata AS metadata
                    ON metadata.Id = detail.uom_id AND metadata.[type] = N'UOM'
                INNER JOIN uoms AS old_uom ON old_uom.code = metadata.Code;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_bill_details_ProductMetadata_product_id",
                table: "bill_details",
                column: "product_id",
                principalTable: "ProductMetadata",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_bill_details_uoms_uom_id",
                table: "bill_details",
                column: "uom_id",
                principalTable: "uoms",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
