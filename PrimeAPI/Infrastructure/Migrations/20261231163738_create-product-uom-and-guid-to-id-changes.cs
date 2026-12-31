using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class createproductuomandguidtoidchanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_product_uoms_ProductMetadata_product_id",
                table: "product_uoms");

            migrationBuilder.DropForeignKey(
                name: "FK_product_uoms_uoms_uom_id",
                table: "product_uoms");

            migrationBuilder.AlterColumn<int>(
                name: "id",
                table: "Products",
                type: "int",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldDefaultValueSql: "NEWID()")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "product_uoms",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "product_uoms",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "SYSUTCDATETIME()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<decimal>(
                name: "conversion_factor",
                table: "product_uoms",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,6)",
                oldPrecision: 18,
                oldScale: 6);

            migrationBuilder.AddColumn<int>(
                name: "base_uom_id",
                table: "product_uoms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_product_uoms_base_uom_id",
                table: "product_uoms",
                column: "base_uom_id");

            migrationBuilder.AddCheckConstraint(
                name: "CK_product_uoms_uom_not_equal_base_uom",
                table: "product_uoms",
                sql: "[uom_id] <> [base_uom_id]");

            migrationBuilder.AddForeignKey(
                name: "FK_product_uoms_ProductMetadata_base_uom_id",
                table: "product_uoms",
                column: "base_uom_id",
                principalTable: "ProductMetadata",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_product_uoms_ProductMetadata_uom_id",
                table: "product_uoms",
                column: "uom_id",
                principalTable: "ProductMetadata",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_product_uoms_Products_product_id",
                table: "product_uoms",
                column: "product_id",
                principalTable: "Products",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_product_uoms_ProductMetadata_base_uom_id",
                table: "product_uoms");

            migrationBuilder.DropForeignKey(
                name: "FK_product_uoms_ProductMetadata_uom_id",
                table: "product_uoms");

            migrationBuilder.DropForeignKey(
                name: "FK_product_uoms_Products_product_id",
                table: "product_uoms");

            migrationBuilder.DropIndex(
                name: "IX_product_uoms_base_uom_id",
                table: "product_uoms");

            migrationBuilder.DropCheckConstraint(
                name: "CK_product_uoms_uom_not_equal_base_uom",
                table: "product_uoms");

            migrationBuilder.DropColumn(
                name: "base_uom_id",
                table: "product_uoms");

            migrationBuilder.AlterColumn<Guid>(
                name: "id",
                table: "Products",
                type: "uniqueidentifier",
                nullable: false,
                defaultValueSql: "NEWID()",
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "product_uoms",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "created_at",
                table: "product_uoms",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AlterColumn<decimal>(
                name: "conversion_factor",
                table: "product_uoms",
                type: "decimal(18,6)",
                precision: 18,
                scale: 6,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)",
                oldPrecision: 18,
                oldScale: 4);

            migrationBuilder.AddForeignKey(
                name: "FK_product_uoms_ProductMetadata_product_id",
                table: "product_uoms",
                column: "product_id",
                principalTable: "ProductMetadata",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_product_uoms_uoms_uom_id",
                table: "product_uoms",
                column: "uom_id",
                principalTable: "uoms",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
