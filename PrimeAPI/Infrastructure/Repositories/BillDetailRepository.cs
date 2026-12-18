using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;

namespace PrimeAPI.Infrastructure.Repositories
{
    public class BillDetailRepository : IBillDetailRepository
    {
        private readonly AppDbContext _context;

        public BillDetailRepository(AppDbContext context) => _context = context;

        public Task<BillDetail?> GetByIdAsync(int id) =>
            _context.BillDetails
                .Include(x => x.Product)
                .Include(x => x.ProductUom)
                .Include(x => x.Uom)
                .Include(x => x.Tax)
                .Include(x => x.Account)
                .Include(x => x.BillHeader)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        public async Task<IReadOnlyList<BillDetail>> GetByDocIdAsync(int docId, int pageNumber, int pageSize) =>
            await _context.BillDetails
                .Include(x => x.Product)
                .Include(x => x.Uom)
                .Where(x => x.DocId == docId && !x.IsDeleted)
                .OrderBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        public Task<int> GetTotalByDocIdAsync(int docId) =>
            _context.BillDetails.CountAsync(x => x.DocId == docId && !x.IsDeleted);

        public async Task<IReadOnlyList<BillDetail>> GetAllByDocIdAsync(int docId) =>
            await _context.BillDetails
                .Where(x => x.DocId == docId && !x.IsDeleted)
                .OrderBy(x => x.Id)
                .ToListAsync();

        public async Task<BillDetail> AddAsync(BillDetail detail)
        {
            _context.BillDetails.Add(detail);
            await _context.SaveChangesAsync();
            return detail;
        }

        public async Task UpdateAsync(BillDetail detail)
        {
            _context.BillDetails.Update(detail);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            var detail = await _context.BillDetails.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (detail == null) return;
            detail.IsDeleted = true;
            detail.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
