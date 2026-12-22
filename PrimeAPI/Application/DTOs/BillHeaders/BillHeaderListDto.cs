using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.DTOs.BillHeaders
{
    public sealed class BillHeaderListDto
    {
        public int Id { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public DocumentType DocumentType { get; set; }
        public DateTime DocumentDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int ContactId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string CurrencyCode { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
    }
}
