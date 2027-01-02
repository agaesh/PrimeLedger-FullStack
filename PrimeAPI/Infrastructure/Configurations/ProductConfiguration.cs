using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrimeAPI.Domain;

namespace PrimeAPI.Infrastructure.Configurations
{
    public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products", table => table.HasCheckConstraint(
                "CK_Products_GlAccountIdsDistinct",
                """
                ([sales_gl_id] IS NULL OR [purchase_gl_id] IS NULL OR [sales_gl_id] <> [purchase_gl_id])
                AND ([sales_gl_id] IS NULL OR [inventory_gl_id] IS NULL OR [sales_gl_id] <> [inventory_gl_id])
                AND ([sales_gl_id] IS NULL OR [cogs_gl_id] IS NULL OR [sales_gl_id] <> [cogs_gl_id])
                AND ([purchase_gl_id] IS NULL OR [inventory_gl_id] IS NULL OR [purchase_gl_id] <> [inventory_gl_id])
                AND ([purchase_gl_id] IS NULL OR [cogs_gl_id] IS NULL OR [purchase_gl_id] <> [cogs_gl_id])
                AND ([inventory_gl_id] IS NULL OR [cogs_gl_id] IS NULL OR [inventory_gl_id] <> [cogs_gl_id])
                """));
            builder.HasKey(product => product.Id);

            builder.Property(product => product.Id)
            .HasColumnName("id")
            .UseIdentityColumn();

            builder.Property(product => product.ProductCode)
                .HasColumnName("product_code")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50)
                .IsRequired();
            builder.Property(product => product.Description)
                .HasColumnName("description")
                .HasColumnType("nvarchar(255)")
                .HasMaxLength(255)
                .IsRequired();
            builder.Property(product => product.GroupCode)
                .HasColumnName("group_code")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);
            builder.Property(product => product.BrandCode)
                .HasColumnName("brand_code")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);
            builder.Property(product => product.SubGroupCode)
                .HasColumnName("sub_group_code")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);
            builder.Property(product => product.CategoryCode)
                .HasColumnName("category_code")
                .HasColumnType("nvarchar(50)")
                .HasMaxLength(50);
            builder.HasOne<ProductMetadata>()
                .WithMany()
                .HasForeignKey(product => product.GroupCode)
                .HasPrincipalKey(metadata => metadata.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Products_ProductMetadata_group_code");
            builder.HasOne<ProductMetadata>()
                .WithMany()
                .HasForeignKey(product => product.BrandCode)
                .HasPrincipalKey(metadata => metadata.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Products_ProductMetadata_brand_code");
            builder.HasOne<ProductMetadata>()
                .WithMany()
                .HasForeignKey(product => product.SubGroupCode)
                .HasPrincipalKey(metadata => metadata.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Products_ProductMetadata_sub_group_code");
            builder.HasOne<ProductMetadata>()
                .WithMany()
                .HasForeignKey(product => product.CategoryCode)
                .HasPrincipalKey(metadata => metadata.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Products_ProductMetadata_category_code");
            builder.Property(product => product.UOM)
                .HasColumnName("uom")
                .HasColumnType("nvarchar(20)")
                .HasMaxLength(20)
                .IsRequired();
            builder.Property(product => product.IsInventory)
                .HasColumnName("is_inventory")
                .HasColumnType("bit")
                .HasDefaultValue(false);
            builder.Property(product => product.IsService)
                .HasColumnName("is_service")
                .HasColumnType("bit")
                .HasDefaultValue(false);
            builder.Property(product => product.IsAssembly)
                .HasColumnName("is_assembly")
                .HasColumnType("bit")
                .HasDefaultValue(false);
            builder.Property(product => product.IsPackage)
                .HasColumnName("is_package")
                .HasColumnType("bit")
                .HasDefaultValue(false);
            builder.Property(product => product.IsDeposit)
                .HasColumnName("is_deposit")
                .HasColumnType("bit")
                .HasDefaultValue(false);
            builder.Property(product => product.IsTaxable)
                .HasColumnName("is_taxable")
                .HasColumnType("bit")
                .HasDefaultValue(false);
            builder.Property(product => product.TaxCode)
                .HasColumnName("tax_code")
                .HasColumnType("nvarchar(30)")
                .HasMaxLength(30);
            builder.Property(product => product.SellingPrice)
                .HasColumnName("selling_price")
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);
            builder.Property(product => product.CostPrice)
                .HasColumnName("cost_price")
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2)
                .HasDefaultValue(0m);
            builder.Property(product => product.SalesGLId)
                .HasColumnName("sales_gl_id")
                .HasColumnType("int")
                .IsRequired(false);
            builder.HasOne<GlAccount>()
                .WithMany()
                .HasForeignKey(product => product.SalesGLId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(product => product.PurchaseGLId)
                .HasColumnName("purchase_gl_id")
                .HasColumnType("int")
                .IsRequired(false);
            builder.HasOne<GlAccount>()
                .WithMany()
                .HasForeignKey(product => product.PurchaseGLId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(product => product.inventoryGLId)
                .HasColumnName("inventory_gl_id")
                .HasColumnType("int")
                .IsRequired(false);
            builder.HasOne<GlAccount>()
                .WithMany()
                .HasForeignKey(product => product.inventoryGLId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(product => product.COGSGLId)
                .HasColumnName("cogs_gl_id")
                .HasColumnType("int")
                .IsRequired(false);
            builder.HasOne<GlAccount>()
                .WithMany()
                .HasForeignKey(product => product.COGSGLId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(product => product.IsActive)
                .HasColumnName("is_active")
                .HasColumnType("bit")
                .HasDefaultValue(true);
            builder.Property(product => product.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("datetime2")
                .HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(product => product.UpdatedAt)
                .HasColumnName("updated_at")
                .HasColumnType("datetime2");
            builder.HasIndex(product => product.ProductCode).IsUnique();
            builder.HasIndex(product => product.ProductCode).IsUnique();
            builder.HasIndex(product => product.PurchaseGLId);
            builder.HasIndex(product => product.inventoryGLId);
            builder.HasIndex(product => product.COGSGLId);
        }
    }
}
