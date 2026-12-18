using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Infrastructure.Repositories
{
    public sealed class BillHeaderRepository : IBillHeaderRepository
    {
        private readonly AppDbContext _context;

        public BillHeaderRepository(AppDbContext context) => _context = context;

        public Task<BillHeader?> GetByIdAsync(int id) =>
            _context.BillHeaders
                .Include(x => x.BillDetails.Where(detail => !detail.IsDeleted))
                .Include(x => x.POHeader)
                .FirstOrDefaultAsync(x => x.Id == id);

        public Task<bool> DocumentNumberExistsAsync(string documentNumber, int? exceptId = null) =>
            _context.BillHeaders.AnyAsync(x =>
                x.DocumentNumber == documentNumber &&
                (!exceptId.HasValue || x.Id != exceptId.Value));

        public async Task<IReadOnlyList<BillHeader>> GetAllAsync(int pageNumber, int pageSize, DocumentType? documentType)
        {
            var query = _context.BillHeaders.AsQueryable();
            if (documentType.HasValue)
                query = query.Where(x => x.DocumentType == documentType.Value);

            return await query
                .OrderByDescending(x => x.DocumentDate)
                .ThenByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public Task<int> GetTotalRecordsAsync(DocumentType? documentType)
        {
            var query = _context.BillHeaders.AsQueryable();
            if (documentType.HasValue)
                query = query.Where(x => x.DocumentType == documentType.Value);
            return query.CountAsync();
        }

        public async Task<BillHeader> AddAsync(BillHeader header)
        {
            _context.BillHeaders.Add(header);
            await _context.SaveChangesAsync();
            return header;
        }

        public async Task UpdateAsync(BillHeader header)
        {
            await _context.SaveChangesAsync();
        }
    }
}
