namespace PrimeLedger.Shared.DTO.Products
{
    /// <summary>Represents a product returned by the API.</summary>
    public sealed record ProductResponse(
        Guid Id,
        string ProductCode,
        string Description,
        string? GroupCode,
        string? BrandCode,
        string? SubGroupCode,
        string? CategoryCode,
        string UOM,
        bool IsInventory,
        bool IsService,
        bool IsAssembly,
        bool IsPackage,
        bool IsDeposit,
        bool IsTaxable,
        string? TaxCode,
        decimal SellingPrice,
        decimal CostPrice,
        int? SalesGLId,
        int? PurchaseGLId,
        int? InventoryGLId,
        int? COGSGLId,
        bool IsActive,
        DateTimeOffset CreatedAt,
        DateTimeOffset? UpdatedAt);
}
