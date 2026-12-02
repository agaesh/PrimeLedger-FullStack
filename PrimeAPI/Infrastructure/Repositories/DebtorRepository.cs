using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Infrasfructure;

namespace PrimeAPI.Infrastructure.Repositories
{
    public class DebtorRepository : IDebtorRepository
    {
        private readonly AppDbContext _context;

        public DebtorRepository(AppDbContext context) => _context = context;

        public Task<Debtor?> GetByIdAsync(int id) =>
            _context.Debtors.Include(d => d.ARControlAccount)
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

        public Task<Debtor?> GetByDebtorCodeAsync(string debtorCode) =>
            _context.Debtors.Include(d => d.ARControlAccount)
                .FirstOrDefaultAsync(d => d.DebtorCode == debtorCode && !d.IsDeleted);

        public async Task<IReadOnlyList<Debtor>> GetAllAsync(int pageNumber, int pageSize, string? search)
        {
            var query = _context.Debtors.Where(d => !d.IsDeleted);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(d => d.DebtorCode.Contains(term) || d.DebtorName.Contains(term));
            }

            return await query.Include(d => d.ARControlAccount)
                .OrderBy(d => d.DebtorCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public Task<int> GetTotalRecordsAsync(string? search)
        {
            var query = _context.Debtors.Where(d => !d.IsDeleted);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(d => d.DebtorCode.Contains(term) || d.DebtorName.Contains(term));
            }
            return query.CountAsync();
        }

        public async Task<Debtor> AddAsync(Debtor debtor)
        {
            _context.Debtors.Add(debtor);
            await _context.SaveChangesAsync();
            return debtor;
        }

        public async Task UpdateAsync(Debtor debtor)
        {
            _context.Debtors.Update(debtor);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            var debtor = await _context.Debtors.FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);
            if (debtor == null) return;
            debtor.IsDeleted = true;
            debtor.IsActive = false;
            debtor.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
