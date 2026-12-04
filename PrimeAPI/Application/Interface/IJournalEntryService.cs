using PrimeAPI.Application.Helpers;

namespace PrimeAPI.Application.Interface
{
    public interface IJournalEntryService
    {
        Task<JournalEntry?> GetByIdAsync(int id);
        Task<PagedResult<JournalEntry>> GetAllAsync(int pageNumber, int pageSize);
        Task<List<JournalVoucherAudit>?> GetAuditTrailAsync(int id);
        Task<int> AddAsync(JournalEntry entry);
        Task<bool> UpdateAsync(int id, JournalEntry entry);
        Task<bool> DeleteAsync(int id);
        Task<JournalEntry?> SubmitAsync(int id);
        Task<JournalEntry?> ApproveAsync(int id);
        Task<JournalEntry?> RejectAsync(int id, string? reason);
        Task<JournalEntry?> ReturnToDraftAsync(int id);
        Task<JournalEntry?> PostAsync(int id);
        Task<JournalEntry?> CancelAsync(int id);
        Task<JournalEntry?> ReverseAsync(int id, DateTime? reversalDate);
    }
}
