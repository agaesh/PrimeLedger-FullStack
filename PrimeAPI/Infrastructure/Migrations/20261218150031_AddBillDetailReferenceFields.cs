using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PrimeAPI.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBillDetailReferenceFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "doc_type",
                table: "bill_details",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ref_id",
                table: "bill_details",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ref_type",
                table: "bill_details",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "doc_type",
                table: "bill_details");

            migrationBuilder.DropColumn(
                name: "ref_id",
                table: "bill_details");

            migrationBuilder.DropColumn(
                name: "ref_type",
                table: "bill_details");
        }
    }
}
