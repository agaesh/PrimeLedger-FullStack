using PrimeLedger.Shared.DTO.BillHeaders;

namespace PrimeAPI.Application.Interface
{
    public interface IPOHeaderService
    {
        Task<POHeaderResponseDto?> GetByIdAsync(int id);
        Task<int> AddAsync(CreatePOHeaderDto dto);
        Task UpdateAsync(UpdatePOHeaderDto dto);
    }
}
