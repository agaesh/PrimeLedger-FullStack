using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;

namespace PrimeAPI.Infrastructure.Repositories
{
    public sealed class ProductUomRepository : IProductUomRepository
    {
        private readonly AppDbContext _context;

        public ProductUomRepository(AppDbContext context) => _context = context;

        public Task<ProductUom?> GetByIdAsync(int id) =>
            _context.ProductUoms.FirstOrDefaultAsync(x => x.Id == id);
    }
}
