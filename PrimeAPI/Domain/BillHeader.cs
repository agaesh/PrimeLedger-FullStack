using PrimeLedger.Shared.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrimeAPI.Domain
{
    [Table("bill_header")]
    public sealed class BillHeader
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("document_number")]
        public string DocumentNumber { get; set; } = string.Empty;

        [Column("document_type")]
        public DocumentType DocumentType { get; set; }

        [Column("document_date")]
        public DateTime DocumentDate { get; set; }

        [Column("due_date")]
        public DateTime? DueDate { get; set; }

        [Column("contact_id")]
        public int ContactId { get; set; }

        [Column("reference_number")]
        public string? ReferenceNumber { get; set; }

        [Column("status")]
        public string Status { get; set; } = "DRAFT";

        [Column("currency_code")]
        public string CurrencyCode { get; set; } = "MYR";

        [Column("exchange_rate")]
        public decimal ExchangeRate { get; set; } = 1m;

        [Column("line_amount_types")]
        public LineAmountTypes LineAmountTypes { get; set; } = LineAmountTypes.EXCLUSIVE;

        [Column("subtotal")]
        public decimal SubTotal { get; set; }

        [Column("total_discount")]
        public decimal TotalDiscount { get; set; }

        [Column("total_tax")]
        public decimal TotalTax { get; set; }

        [Column("total_amount")]
        public decimal TotalAmount { get; set; }

        [Column("remarks")]
        public string? Remarks { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        public ICollection<BillDetail> BillDetails { get; set; } = new List<BillDetail>();
        public POHeader? POHeader { get; set; }
    }
}
