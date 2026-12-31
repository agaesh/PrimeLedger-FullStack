using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrimeAPI.Domain;

namespace PrimeAPI.Infrastructure.Configurations
{
    public sealed class ProductUOMConfiguration : IEntityTypeConfiguration<ProductUom>
    {
        public void Configure(EntityTypeBuilder<ProductUom> builder)
        {
            builder.ToTable("product_uoms", table =>
            {
                // Rule 2: Prevent selecting the same UOM ID for both UomId and BaseUomId
                table.HasCheckConstraint("CK_product_uoms_uom_not_equal_base_uom", "[uom_id] <> [base_uom_id]");
            });

            builder.HasKey(pu => pu.Id);

            builder.Property(pu => pu.Id)
                .HasColumnName("id")
                .UseIdentityColumn();

            // 1. FK to Products table (Products.id)
            builder.Property(pu => pu.ProductId)
                .HasColumnName("product_id")
                .HasColumnType("int")
                .IsRequired();

            builder.HasOne(pu => pu.Product)
                .WithMany()
                .HasForeignKey(pu => pu.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. FK to UOM Setup table (ProductMetadata.id)
            builder.Property(pu => pu.UomId)
                .HasColumnName("uom_id")
                .HasColumnType("int")
                .IsRequired();

            builder.HasOne(pu => pu.Uom)
                .WithMany()
                .HasForeignKey(pu => pu.UomId)
                .OnDelete(DeleteBehavior.Restrict);

            // 3. FK to UOM Setup table (ProductMetadata.id)
            builder.Property(pu => pu.BaseUomId)
                .HasColumnName("base_uom_id")
                .HasColumnType("int")
                .IsRequired();

            builder.HasOne(pu => pu.BaseUom)
                .WithMany()
                .HasForeignKey(pu => pu.BaseUomId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(pu => pu.ConversionFactor)
                .HasColumnName("conversion_factor")
                .HasColumnType("decimal(18,4)")
                .HasPrecision(18, 4)
                .IsRequired();

            builder.Property(pu => pu.IsActive)
                .HasColumnName("is_active")
                .HasColumnType("bit")
                .HasDefaultValue(true);

            builder.Property(pu => pu.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");

            builder.Property(pu => pu.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("datetime2");

            // Rule 1: Composite Unique Key preventing duplicate UOM for the same Product
            builder.HasIndex(pu => new { pu.ProductId, pu.UomId }).IsUnique();
            builder.HasIndex(pu => pu.BaseUomId);
        }
    }
}