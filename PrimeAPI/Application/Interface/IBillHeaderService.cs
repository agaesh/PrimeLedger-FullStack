using PrimeAPI.Application.DTOs.BillHeaders;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Interface
{
    public interface IBillHeaderService
    {
        Task<BillHeaderResponseDto?> GetByIdAsync(int id);
        Task<(IReadOnlyList<BillHeaderListDto> Items, int TotalRecords)> GetAllAsync(
            int pageNumber, int pageSize, DocumentType? documentType);
        Task<int> AddAsync(CreateBillHeaderDto dto);
        Task UpdateAsync(UpdateBillHeaderDto dto);
    }
}
