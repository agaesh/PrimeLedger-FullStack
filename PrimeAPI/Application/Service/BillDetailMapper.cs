using PrimeAPI.Domain;
using PrimeAPI.Application.DTOs.BillDetails;

namespace PrimeAPI.Application.Service
{
    public static class BillDetailMapper
    {
        public static BillDetailDto ToDto(BillDetail detail) => new()
        {
            Id = detail.Id,
            DocId = detail.DocId,
            DocType = detail.DocType,
            DocumentType = detail.DocumentType,
            RefType = detail.RefType,
            RefId = detail.RefId,
            RefDetailId = detail.RefDetailId,
            ProductId = detail.ProductId,
            ProductUomId = detail.ProductUomId,
            UomId = detail.UomId,
            TaxId = detail.TaxId,
            AccountId = detail.AccountId,
            UomQuantity = detail.UomQuantity,
            Quantity = detail.Quantity,
            BaseQuantity = detail.BaseQuantity,
            Amount = detail.Amount,
            DiscountRate = detail.DiscountRate,
            DiscountAmount = detail.DiscountAmount,
            Subtotal = detail.Subtotal,
            TaxRate = detail.TaxRate,
            TaxAmount = detail.TaxAmount,
            SubtotalInclTax = detail.SubtotalInclTax,
            Description = detail.Description,
            Remarks = detail.Remarks,
            CreatedAt = detail.CreatedAt,
            UpdatedAt = detail.UpdatedAt
        };
    }
}
