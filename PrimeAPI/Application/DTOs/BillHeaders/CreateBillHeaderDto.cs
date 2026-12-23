using PrimeLedger.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace PrimeAPI.Application.DTOs.BillHeaders
{
    public sealed class CreateBillHeaderDto
    {
        [Required, MaxLength(50)]
        public string DocumentNumber { get; set; } = string.Empty;
        [Required]
        public DocumentType DocumentType { get; set; }
        [Required]
        public DateTime DocumentDate { get; set; }
        public DateTime? DueDate { get; set; }
        [Required, Range(1, int.MaxValue)]
        public int ContactId { get; set; }
        [MaxLength(100)]
        public string? ReferenceNumber { get; set; }
        [Required, MaxLength(20)]
        public string Status { get; set; } = "DRAFT";
        [Required, StringLength(3, MinimumLength = 3)]
        public string CurrencyCode { get; set; } = "MYR";
        [Range(typeof(decimal), "0.000001", "999999999999999")]
        public decimal ExchangeRate { get; set; } = 1m;
        [Required]
        public LineAmountTypes LineAmountTypes { get; set; } = LineAmountTypes.EXCLUSIVE;
        [MaxLength(1000)]
        public string? Remarks { get; set; }
        public IReadOnlyList<CreateBillHeaderDetailDto> Details { get; set; } = Array.Empty<CreateBillHeaderDetailDto>();
    }
}
