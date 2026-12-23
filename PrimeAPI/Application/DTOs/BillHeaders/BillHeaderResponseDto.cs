using PrimeAPI.Application.DTOs.BillDetails;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.DTOs.BillHeaders
{
    public sealed class BillHeaderResponseDto
    {
        public int Id { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public DocumentType DocumentType { get; set; }
        public DateTime DocumentDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int ContactId { get; set; }
        public string? ReferenceNumber { get; set; }
        public string Status { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; }
        public LineAmountTypes LineAmountTypes { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalTax { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public IReadOnlyList<BillDetailDto> Details { get; set; } = Array.Empty<BillDetailDto>();
        public POHeaderResponseDto? POHeader { get; set; }
    }
}
