using PrimeAPI.Application.DTOs.BillDetails;

namespace PrimeAPI.Application.Interface
{
    public interface IBillDetailService
    {
        Task<BillDetailDto?> GetByIdAsync(int id);
        Task<(IReadOnlyList<BillDetailDto> Items, int TotalRecords)> GetByDocIdAsync(int docId, int pageNumber, int pageSize);
        Task<int> AddAsync(CreateBillDetailDto dto);
        Task UpdateAsync(UpdateBillDetailDto dto);
        Task SoftDeleteAsync(int id);
    }
}
