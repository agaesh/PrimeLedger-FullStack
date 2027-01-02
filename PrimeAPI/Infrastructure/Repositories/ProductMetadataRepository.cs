using PrimeAPI.Domain;
using Microsoft.EntityFrameworkCore;
using PrimeAPI.Infrasfructure;
using PrimeAPI.Application.Interface;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Repositories
{
    public class ProductMetadataRepository : IProductMetadataRepository
    {
        private readonly AppDbContext _context;

        public ProductMetadataRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // ✅ Get by Id
        public async Task<ProductMetadata?> GetByIdAsync(int id)
        {
            return await _context.ProductMetadata
                .AsNoTracking() // prevents tracking overhead for read-only queries
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<(IReadOnlyList<ProductMetadata> Items, int TotalRecords)> GetByCodeTypePagedAsync(
            Codetype codeType,
            int pageNumber,
            int pageSize)
        {
            var query = _context.ProductMetadata
                .AsNoTracking()
                .Where(x => x.type == codeType);

            return await GetPageAsync(query, pageNumber, pageSize);
        }

        public async Task<(IReadOnlyList<ProductMetadata> Items, int TotalRecords)> GetByParentCodePagedAsync(
            Codetype codeType,
            int parentId,
            int pageNumber,
            int pageSize)
        {
            var query = _context.ProductMetadata
                .AsNoTracking()
                .Where(x => x.type == codeType && x.ParentId == parentId);

            return await GetPageAsync(query, pageNumber, pageSize);
        }

        // ✅ Add new entity
        public async Task<ProductMetadata> AddAsync(ProductMetadata entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            await _context.ProductMetadata.AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        // ✅ Update existing entity
        public async Task UpdateAsync(ProductMetadata entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            _context.ProductMetadata.Update(entity);
            await _context.SaveChangesAsync();
        }

        // ✅ Delete by Id
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.ProductMetadata.FindAsync(id);
            if (entity == null) return false;

            // Hard delete: remove from database
            _context.ProductMetadata.Remove(entity);
            await _context.SaveChangesAsync();

            return true;
        }

        // ✅ Check existence
        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.ProductMetadata.AnyAsync(x => x.Id == id);
        }

        public async Task<bool> ExistChildren(int id)
        {
            return await _context.ProductMetadata
                .Where(x => x.Id == id)
                .AnyAsync(x => x.Children.Any());
        }

        private static async Task<(IReadOnlyList<ProductMetadata> Items, int TotalRecords)> GetPageAsync(
            IQueryable<ProductMetadata> query,
            int pageNumber,
            int pageSize)
        {
            var totalRecords = await query.CountAsync();
            var items = await query
                .OrderBy(x => x.Code)
                .ThenBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalRecords);
        }
    }
}
