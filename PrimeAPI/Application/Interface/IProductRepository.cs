using PrimeAPI.Domain;
using PrimeAPI.Application.Models;

namespace PrimeAPI.Application.Interface
{
    public interface IProductRepository
    {
        Task<List<Product>> GetProductsAsync(
            int pageNumber,
            int pageSize,
            ProductFilters filters,
            CancellationToken cancellationToken);
        Task<int> GetProductsCountAsync(ProductFilters filters, CancellationToken cancellationToken);
        Task<Product> AddAsync(Product product, CancellationToken cancellationToken);
        Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task UpdateAsync(Product product, CancellationToken cancellationToken);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
    }
}
