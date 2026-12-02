using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;

namespace PrimeAPI.Infrastructure.Repositories
{
    public class CreditorRepository : ICreditorRepository
    {
        private readonly AppDbContext _context;

        public CreditorRepository(AppDbContext context) => _context = context;

        public Task<Creditor?> GetByIdAsync(int id) =>
            _context.Creditors.Include(c => c.APControlAccount)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

        public Task<Creditor?> GetByCreditorCodeAsync(string creditorCode) =>
            _context.Creditors.Include(c => c.APControlAccount)
                .FirstOrDefaultAsync(c => c.CreditorCode == creditorCode && !c.IsDeleted);

        public async Task<IReadOnlyList<Creditor>> GetAllAsync(int pageNumber, int pageSize, string? search)
        {
            var query = _context.Creditors.Where(c => !c.IsDeleted);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(c => c.CreditorCode.Contains(term) || c.CreditorName.Contains(term));
            }
            return await query.Include(c => c.APControlAccount)
                .OrderBy(c => c.CreditorCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public Task<int> GetTotalRecordsAsync(string? search)
        {
            var query = _context.Creditors.Where(c => !c.IsDeleted);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(c => c.CreditorCode.Contains(term) || c.CreditorName.Contains(term));
            }
            return query.CountAsync();
        }

        public async Task<Creditor> AddAsync(Creditor creditor)
        {
            _context.Creditors.Add(creditor);
            await _context.SaveChangesAsync();
            return creditor;
        }

        public async Task UpdateAsync(Creditor creditor)
        {
            _context.Creditors.Update(creditor);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            var creditor = await _context.Creditors.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            if (creditor == null) return;
            creditor.IsDeleted = true;
            creditor.IsActive = false;
            creditor.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
