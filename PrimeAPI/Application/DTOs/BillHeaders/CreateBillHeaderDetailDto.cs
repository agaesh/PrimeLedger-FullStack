using System.ComponentModel.DataAnnotations;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.DTOs.BillHeaders
{
    public sealed class CreateBillHeaderDetailDto
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int ProductUomId { get; set; }
        [Required]
        public int UomId { get; set; }
        public int? TaxId { get; set; }
        public int? AccountId { get; set; }
        public int? RefId { get; set; }
        public DocumentType? RefType { get; set; }
        public int? RefDetailId { get; set; }
        [Range(typeof(decimal), "0.0001", "99999999999999")]
        public decimal Quantity { get; set; }
        [Range(typeof(decimal), "0", "999999999999999")]
        public decimal Amount { get; set; }
        [Range(typeof(decimal), "0", "100")]
        public decimal DiscountRate { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        [MaxLength(1000)]
        public string? Remarks { get; set; }
    }
}
