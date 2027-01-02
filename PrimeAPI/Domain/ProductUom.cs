using System.ComponentModel.DataAnnotations.Schema;

namespace PrimeAPI.Domain
{
    [Table("product_uoms")]
    public class ProductUom
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("uom_id")]
        public int UomId { get; set; }

        [Column("base_uom_id")]
        public int BaseUomId { get; set; }

        [Column("conversion_factor", TypeName = "decimal(18,4)")]
        public decimal ConversionFactor { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        public Product? Product { get; set; }

        public ProductMetadata? Uom { get; set; }

        public ProductMetadata? BaseUom { get; set; }
    }
}
