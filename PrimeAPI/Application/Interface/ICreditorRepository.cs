using PrimeAPI.Domain;

namespace PrimeAPI.Application.Interface
{
    public interface ICreditorRepository
    {
        Task<Creditor?> GetByIdAsync(int id);
        Task<Creditor?> GetByCreditorCodeAsync(string creditorCode);
        Task<IReadOnlyList<Creditor>> GetAllAsync(int pageNumber, int pageSize, string? search);
        Task<int> GetTotalRecordsAsync(string? search);
        Task<Creditor> AddAsync(Creditor creditor);
        Task UpdateAsync(Creditor creditor);
        Task SoftDeleteAsync(int id);
    }
}
