using PrimeLedger.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace PrimeAPI.Application.DTOs.BillDetails
{
    public sealed class UpdateBillDetailDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public int DocId { get; set; }
        [MaxLength(50)]
        public string? DocType { get; set; }
        [Required]
        public DocumentType DocumentType { get; set; }
        [MaxLength(50)]
        public DocumentType? RefType { get; set; }
        public int? RefId { get; set; }
        public int? RefDetailId { get; set; }
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int ProductUomId { get; set; }
        [Required]
        public int UomId { get; set; }
        public int? TaxId { get; set; }
        public int? AccountId { get; set; }
        [Required]
        public decimal Quantity { get; set; }
        [Required]
        public decimal Amount { get; set; }
        [Range(0, 100)]
        public decimal DiscountRate { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }
        [MaxLength(1000)]
        public string? Remarks { get; set; }
    }
}
