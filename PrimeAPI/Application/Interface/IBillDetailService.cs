using PrimeLedger.Shared.DTO.BillDetails;

namespace PrimeAPI.Application.Interface
{
    public interface IBillDetailService
    {
        Task<BillDetailDto?> GetByIdAsync(int id);
        Task<IReadOnlyList<BillDetailDto>> GetByDocIdAsync(int docId);
        Task<int> AddAsync(CreateBillDetailDto dto);
        Task UpdateAsync(UpdateBillDetailDto dto);
        Task SoftDeleteAsync(int id);
    }
}
