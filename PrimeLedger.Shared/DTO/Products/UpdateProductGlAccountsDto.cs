namespace PrimeLedger.Shared.DTO.Products
{
    /// <summary>GL account IDs to assign to a product. Null clears an optional assignment.</summary>
    public sealed record UpdateProductGlAccountsDto
    {
        public int? SalesGLId { get; init; }
        public int? PurchaseGLId { get; init; }
        public int? InventoryGLId { get; init; }
        public int? COGSGLId { get; init; }
    }
}
