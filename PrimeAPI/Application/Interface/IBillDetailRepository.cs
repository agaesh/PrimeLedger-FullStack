using PrimeAPI.Domain;

namespace PrimeAPI.Application.Interface
{
    public interface IBillDetailRepository
    {
        Task<BillDetail?> GetByIdAsync(int id);
        Task<IReadOnlyList<BillDetail>> GetByDocIdAsync(int docId, int pageNumber, int pageSize);
        Task<IReadOnlyList<BillDetail>> GetAllByDocIdAsync(int docId);
        Task<int> GetTotalByDocIdAsync(int docId);
        Task<BillDetail> AddAsync(BillDetail detail);
        Task UpdateAsync(BillDetail detail);
        Task SoftDeleteAsync(int id);
    }
}
