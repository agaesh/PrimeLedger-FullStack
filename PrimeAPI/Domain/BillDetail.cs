using PrimeLedger.Shared.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrimeAPI.Domain
{
    [Table("bill_details")]
    public class BillDetail
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("doc_id")]
        public int DocId { get; set; }

        [Column("doc_type")]
        public string? DocType { get; set; }

        [Column("document_type")]
        public DocumentType DocumentType { get; set; }

        [Column("ref_type")]
        public DocumentType? RefType { get; set; }

        [Column("ref_id")]
        public int? RefId { get; set; }

        [Column("ref_detail_id")]
        public int? RefDetailId { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("product_uom_id")]
        public int ProductUomId { get; set; }

        [Column("uom_id")]
        public int UomId { get; set; }

        [Column("tax_id")]
        public int? TaxId { get; set; }

        [Column("account_id")]
        public int? AccountId { get; set; }

        [Column("uom_quantity")]
        public decimal UomQuantity { get; set; }

        [Column("quantity")]
        public decimal Quantity { get; set; }

        [Column("base_quantity")]
        public decimal BaseQuantity { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("discount_rate")]
        public decimal DiscountRate { get; set; }

        [Column("discount_amount")]
        public decimal DiscountAmount { get; set; }

        [Column("subtotal")]
        public decimal Subtotal { get; set; }

        [Column("tax_rate")]
        public decimal TaxRate { get; set; }

        [Column("tax_amount")]
        public decimal TaxAmount { get; set; }

        [Column("subtotal_incl_tax")]
        public decimal SubtotalInclTax { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("remarks")]
        public string? Remarks { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("is_deleted")]
        public bool IsDeleted { get; set; }

        public Product? Product { get; set; }
        public ProductUom? ProductUom { get; set; }
        public ProductMetadata? Uom { get; set; }
        public TaxTreatment? Tax { get; set; }
        public GlAccount? Account { get; set; }
        public BillHeader? BillHeader { get; set; }
        public BillHeader? SourceBillHeader { get; set; }
        public BillDetail? SourceDetail { get; set; }
    }
}
