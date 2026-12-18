using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;

namespace PrimeAPI.Infrastructure.Repositories
{
    public sealed class POHeaderRepository : IPOHeaderRepository
    {
        private readonly AppDbContext _context;

        public POHeaderRepository(AppDbContext context) => _context = context;

        public Task<POHeader?> GetByIdAsync(int id) =>
            _context.POHeaders
                .Include(x => x.BillHeader)
                .FirstOrDefaultAsync(x => x.Id == id);

        public Task<POHeader?> GetByBillHeaderIdAsync(int billHeaderId) =>
            _context.POHeaders
                .Include(x => x.BillHeader)
                .FirstOrDefaultAsync(x => x.BillHeaderId == billHeaderId);

        public async Task<POHeader> AddAsync(POHeader header)
        {
            _context.POHeaders.Add(header);
            await _context.SaveChangesAsync();
            return header;
        }

        public async Task UpdateAsync(POHeader header)
        {
            await _context.SaveChangesAsync();
        }
    }
}
