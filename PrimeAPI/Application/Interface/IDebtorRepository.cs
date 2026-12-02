using PrimeAPI.Domain;

namespace PrimeAPI.Application.Interface
{
    public interface IDebtorRepository
    {
        Task<Debtor?> GetByIdAsync(int id);
        Task<Debtor?> GetByDebtorCodeAsync(string debtorCode);
        Task<IReadOnlyList<Debtor>> GetAllAsync(int pageNumber, int pageSize, string? search);
        Task<int> GetTotalRecordsAsync(string? search);
        Task<Debtor> AddAsync(Debtor debtor);
        Task UpdateAsync(Debtor debtor);
        Task SoftDeleteAsync(int id);
    }
}
