using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.DTOs.BillDetails
{
    public sealed class BillDetailDto
    {
        public int Id { get; set; }
        public int DocId { get; set; }
        public string? DocType { get; set; }
        public DocumentType DocumentType { get; set; }
        public DocumentType? RefType { get; set; }
        public int? RefId { get; set; }
        public int? RefDetailId { get; set; }
        public int ProductId { get; set; }
        public int ProductUomId { get; set; }
        public int UomId { get; set; }
        public int? TaxId { get; set; }
        public int? AccountId { get; set; }
        public decimal UomQuantity { get; set; }
        public decimal Quantity { get; set; }
        public decimal BaseQuantity { get; set; }
        public decimal Amount { get; set; }
        public decimal DiscountRate { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Subtotal { get; set; }
        public decimal TaxRate { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal SubtotalInclTax { get; set; }
        public string? Description { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
