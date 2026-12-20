using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;
using PrimeAPI.Application.Models;

namespace PrimeAPI.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task<List<Product>> GetProductsAsync(
            int pageNumber,
            int pageSize,
            ProductFilters filters,
            CancellationToken cancellationToken)
        {
            return ApplyFilters(_context.Products, filters)
                .AsNoTracking()
                .OrderBy(product => product.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
        }

        public Task<int> GetProductsCountAsync(ProductFilters filters, CancellationToken cancellationToken)
        {
            return ApplyFilters(_context.Products, filters).CountAsync(cancellationToken);
        }

        private static IQueryable<Product> ApplyFilters(
            IQueryable<Product> query,
            ProductFilters filters)
        {
            if (!string.IsNullOrWhiteSpace(filters.ProductCode))
            {
                var productCode = filters.ProductCode.Trim();
                query = query.Where(product => product.ProductCode.Contains(productCode));
            }

            if (!string.IsNullOrWhiteSpace(filters.Description))
            {
                var description = filters.Description.Trim();
                query = query.Where(product => product.Description.Contains(description));
            }

            if (!string.IsNullOrWhiteSpace(filters.GroupCode))
            {
                var groupCode = filters.GroupCode.Trim();
                query = query.Where(product => product.GroupCode != null && product.GroupCode.Contains(groupCode));
            }

            if (!string.IsNullOrWhiteSpace(filters.BrandCode))
            {
                var brandCode = filters.BrandCode.Trim();
                query = query.Where(product => product.BrandCode != null && product.BrandCode.Contains(brandCode));
            }

            if (!string.IsNullOrWhiteSpace(filters.SubGroupCode))
            {
                var subGroupCode = filters.SubGroupCode.Trim();
                query = query.Where(product => product.SubGroupCode != null && product.SubGroupCode.Contains(subGroupCode));
            }

            if (filters.IsInventory.HasValue)
            {
                query = query.Where(product => product.IsInventory == filters.IsInventory.Value);
            }

            if (filters.IsPackage.HasValue)
            {
                query = query.Where(product => product.IsPackage == filters.IsPackage.Value);
            }

            if (filters.IsAssembly.HasValue)
            {
                query = query.Where(product => product.IsAssembly == filters.IsAssembly.Value);
            }

            if (filters.IsService.HasValue)
            {
                query = query.Where(product => product.IsService == filters.IsService.Value);
            }

            return query;
        }

        public async Task<Product> AddAsync(Product product, CancellationToken cancellationToken)
        {
            await _context.Products.AddAsync(product, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return product;
        }

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
        }

        public async Task UpdateAsync(Product product, CancellationToken cancellationToken)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
            if (product == null) return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
