using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;

namespace PrimeAPI.Infrastructure.Repositories
{
    public class UomRepository : IUomRepository
    {
        private readonly AppDbContext _context;

        public UomRepository(AppDbContext context) => _context = context;

        public Task<List<Uom>> GetAllAsync(CancellationToken cancellationToken) =>
            _context.Uoms
                .AsNoTracking()
                .OrderBy(x => x.Code)
                .ToListAsync(cancellationToken);

        public Task<Uom?> GetByIdAsync(int id) =>
            _context.Uoms.FirstOrDefaultAsync(x => x.Id == id);

        public Task<ProductUom?> GetProductUomAsync(int productUomId) =>
            _context.ProductUoms
                .Include(x => x.Product)
                .Include(x => x.Uom)
                .FirstOrDefaultAsync(x => x.Id == productUomId);
    }
}
