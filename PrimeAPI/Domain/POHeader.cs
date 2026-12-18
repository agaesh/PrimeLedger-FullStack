using PrimeLedger.Shared.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrimeAPI.Domain
{
    [Table("purchase_order_header")]
    public sealed class POHeader
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("bill_header_id")]
        public int BillHeaderId { get; set; }

        [Column("document_type")]
        public DocumentType DocumentType { get; private set; } = DocumentType.PO;

        [Column("expected_delivery_date")]
        public DateTime? ExpectedDeliveryDate { get; set; }

        [Column("expected_arrival_date")]
        public DateTime? ExpectedArrivalDate { get; set; }

        [Column("delivery_address")]
        public string? DeliveryAddress { get; set; }

        [Column("attention_to")]
        public string? AttentionTo { get; set; }

        [Column("telephone")]
        public string? Telephone { get; set; }

        [Column("delivery_instructions")]
        public string? DeliveryInstructions { get; set; }

        public BillHeader? BillHeader { get; set; }
    }
}
