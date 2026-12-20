namespace PrimeAPI.Application.Models
{
    public sealed class ProductFilters
    {
        public string? ProductCode { get; init; }
        public string? Description { get; init; }
        public string? GroupCode { get; init; }
        public string? BrandCode { get; init; }
        public string? SubGroupCode { get; init; }
        public bool? IsInventory { get; init; }
        public bool? IsPackage { get; init; }
        public bool? IsAssembly { get; init; }
        public bool? IsService { get; init; }
    }
}
