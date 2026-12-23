using PrimeAPI.Application.DTOs.Debtor;

namespace PrimeAPI.Application.Interface
{
    public interface IDebtorService
    {
        Task<DebtorDTO?> GetByIdAsync(int id);
        Task<DebtorDTO?> GetByDebtorCodeAsync(string debtorCode);
        Task<(IReadOnlyList<DebtorDTO> Items, int TotalRecords)> GetAllAsync(int pageNumber, int pageSize, string? search);
        Task<int> AddAsync(DebtorCreateDTO dto);
        Task UpdateAsync(DebtorUpdateDTO dto);
        Task SoftDeleteAsync(int id);
    }
}
