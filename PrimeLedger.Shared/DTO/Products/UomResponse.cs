namespace PrimeLedger.Shared.DTO.Products
{
    /// <summary>Represents a unit of measure available for products.</summary>
    public sealed record UomResponse(
        int Id,
        string Code,
        string Name,
        bool IsActive,
        DateTimeOffset CreatedAt,
        DateTimeOffset? UpdatedAt);
}
