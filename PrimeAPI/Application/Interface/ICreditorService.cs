using PrimeAPI.Application.DTOs.Creditor;

namespace PrimeAPI.Application.Interface
{
    public interface ICreditorService
    {
        Task<CreditorDTO?> GetByIdAsync(int id);
        Task<CreditorDTO?> GetByCreditorCodeAsync(string creditorCode);
        Task<(IReadOnlyList<CreditorDTO> Items, int TotalRecords)> GetAllAsync(int pageNumber, int pageSize, string? search);
        Task<int> AddAsync(CreditorCreateDTO dto);
        Task UpdateAsync(CreditorUpdateDTO dto);
        Task SoftDeleteAsync(int id);
    }
}
