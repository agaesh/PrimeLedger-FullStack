using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSeparateUomTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM dbo.uoms AS old_uom
                    INNER JOIN dbo.ProductMetadata AS metadata
                        ON metadata.Code = old_uom.code
                    WHERE COALESCE(metadata.[type], N'') <> N'UOM'
                )
                    THROW 51032, 'A UOM code conflicts with non-UOM product metadata.', 1;

                INSERT INTO dbo.ProductMetadata
                    (Code, Description, [type], status, parent_id, isDeleted, created_at, updated_at)
                SELECT old_uom.code,
                       old_uom.name,
                       N'UOM',
                       CASE WHEN old_uom.is_active = 1 THEN N'ACTIVE' ELSE N'INACTIVE' END,
                       NULL,
                       0,
                       old_uom.created_at,
                       old_uom.updated_at
                FROM dbo.uoms AS old_uom
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM dbo.ProductMetadata AS metadata
                    WHERE metadata.Code = old_uom.code
                );
                """);

            migrationBuilder.DropTable(
                name: "uoms");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "uoms",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    is_active = table.Column<bool>(type: "bit", nullable: false),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_uoms", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_uoms_code",
                table: "uoms",
                column: "code",
                unique: true);

            migrationBuilder.Sql(
                """
                INSERT INTO dbo.uoms (code, name, is_active, created_at, updated_at)
                SELECT metadata.Code,
                       metadata.Description,
                       CASE WHEN metadata.status = N'ACTIVE' THEN CONVERT(bit, 1) ELSE CONVERT(bit, 0) END,
                       metadata.created_at,
                       metadata.updated_at
                FROM dbo.ProductMetadata AS metadata
                WHERE metadata.[type] = N'UOM';
                """);
        }
    }
}
