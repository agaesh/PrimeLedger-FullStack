namespace PrimeAPI.Application.Interface
{
    public interface IJournalEntryRepository
    {
        Task<JournalEntry?> GetByIdAsync(int id);
        Task<List<JournalEntry>> GetAllAsync(int pageNumber, int pageSize);
        Task<int> GetTotalCountAsync();
        Task<List<JournalVoucherAudit>> GetAuditTrailAsync(int id);
        Task<int> AddAsync(JournalEntry entry, JournalVoucherAudit audit);
        Task<bool> UpdateDraftAsync(int id, JournalEntry entry, JournalVoucherAudit audit);
        Task<bool> DeleteDraftAsync(int id);
        Task<JournalEntry?> SubmitAsync(int id, JournalVoucherAudit audit);
        Task<JournalEntry?> TransitionAsync(
            int id,
            JournalVoucherStatus expectedStatus,
            JournalVoucherStatus targetStatus,
            JournalVoucherAudit audit,
            DateTime? postedAt = null);
        Task<JournalEntry?> ReverseAsync(
            int id,
            DateTime reversalDate,
            JournalVoucherAudit originalAudit,
            JournalVoucherAudit reversalAudit);
    }
}
