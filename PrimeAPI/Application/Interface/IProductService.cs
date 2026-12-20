using PrimeAPI.Domain;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.Models;
using PrimeLedger.Shared.DTO.Products;

namespace PrimeAPI.Application.Interface
{
    public interface IProductService
    {
        Task<PagedResult<ProductResponse>> GetProductsAsync(
            int pageNumber,
            int pageSize,
            ProductFilters filters,
            CancellationToken cancellationToken);
        Task<ProductResponse> CreateProductAsync(
            CreateProductDto createProductDto,
            CancellationToken cancellationToken);
        Task<ProductResponse?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<ProductResponse?> UpdateProductAsync(
            Guid id,
            UpdateProductDto updateProductDto,
            CancellationToken cancellationToken);
        Task<bool> DeleteProductAsync(Guid id, CancellationToken cancellationToken);
        Task<bool> UpdateProductGlAccountsAsync(
            Guid id,
            UpdateProductGlAccountsDto updateGlAccountsDto,
            CancellationToken cancellationToken);
        Task<List<UomResponse>> GetProductUomsAsync(CancellationToken cancellationToken);
    }
}
