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
        Task<ProductResponse?> GetProductByIdAsync(int id, CancellationToken cancellationToken);
        Task<ProductResponse?> UpdateProductAsync(
            int id,
            UpdateProductDto updateProductDto,
            CancellationToken cancellationToken);
        Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken);
        Task<bool> UpdateProductGlAccountsAsync(
            int id,
            UpdateProductGlAccountsDto updateGlAccountsDto,
            CancellationToken cancellationToken);
        Task<PagedResult<UomResponse>> GetProductUomsAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);
    }
}
