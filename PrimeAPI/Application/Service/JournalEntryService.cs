using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.Interface;

namespace PrimeAPI.Application.Service
{
    public class JournalEntryService : IJournalEntryService
    {
        private const int MaxPageSize = 100;
        private readonly IJournalEntryRepository _repository;

        public JournalEntryService(IJournalEntryRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public Task<JournalEntry?> GetByIdAsync(int id)
        {
            return _repository.GetByIdAsync(id);
        }

        public async Task<List<JournalVoucherAudit>?> GetAuditTrailAsync(int id)
        {
            if (await _repository.GetByIdAsync(id) == null)
            {
                return null;
            }

            return await _repository.GetAuditTrailAsync(id);
        }

        public async Task<PagedResult<JournalEntry>> GetAllAsync(int pageNumber, int pageSize)
        {
            if (pageNumber <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than zero.");
            }

            if (pageSize <= 0 || pageSize > MaxPageSize)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(pageSize),
                    $"Page size must be between 1 and {MaxPageSize}.");
            }

            if ((long)(pageNumber - 1) * pageSize > int.MaxValue)
            {
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "The requested page is too large.");
            }

            var items = await _repository.GetAllAsync(pageNumber, pageSize);
            var totalRecords = await _repository.GetTotalCountAsync();

            return new PagedResult<JournalEntry>
            {
                Items = items,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };
        }

        public Task<int> AddAsync(JournalEntry entry)
        {
            ArgumentNullException.ThrowIfNull(entry);
            entry.Status = JournalVoucherStatus.Draft;
            entry.PostedAt = null;
            entry.ReversalJournalVoucherId = null;
            entry.ReversedJournalVoucherId = null;

            return _repository.AddAsync(entry, CreateAudit(JournalVoucherAuditAction.Created));
        }

        public Task<bool> UpdateAsync(int id, JournalEntry entry)
        {
            ArgumentNullException.ThrowIfNull(entry);
            return _repository.UpdateDraftAsync(
                id,
                entry,
                CreateAudit(JournalVoucherAuditAction.Updated));
        }

        public Task<bool> DeleteAsync(int id)
        {
            return _repository.DeleteDraftAsync(id);
        }

        public async Task<JournalEntry?> SubmitAsync(int id)
        {
            var entry = await GetExpectedStatusAsync(id, JournalVoucherStatus.Draft);
            if (entry == null)
            {
                return null;
            }

            ValidateEntry(entry);
            return await _repository.TransitionAsync(
                id,
                JournalVoucherStatus.Draft,
                JournalVoucherStatus.Submitted,
                CreateAudit(JournalVoucherAuditAction.Submitted));
        }

        public Task<JournalEntry?> ApproveAsync(int id)
        {
            return TransitionAsync(
                id,
                JournalVoucherStatus.Submitted,
                JournalVoucherStatus.Approved,
                JournalVoucherAuditAction.Approved);
        }

        public Task<JournalEntry?> RejectAsync(int id, string? reason)
        {
            return TransitionAsync(
                id,
                JournalVoucherStatus.Submitted,
                JournalVoucherStatus.Rejected,
                JournalVoucherAuditAction.Rejected,
                reason);
        }

        public Task<JournalEntry?> ReturnToDraftAsync(int id)
        {
            return TransitionAsync(
                id,
                JournalVoucherStatus.Rejected,
                JournalVoucherStatus.Draft,
                JournalVoucherAuditAction.ReturnedToDraft);
        }

        public async Task<JournalEntry?> PostAsync(int id)
        {
            var entry = await GetExpectedStatusAsync(id, JournalVoucherStatus.Approved);
            if (entry == null)
            {
                return null;
            }

            ValidateEntry(entry);
            var postedAt = DateTime.UtcNow;
            return await _repository.TransitionAsync(
                id,
                JournalVoucherStatus.Approved,
                JournalVoucherStatus.Posted,
                CreateAudit(JournalVoucherAuditAction.Posted),
                postedAt);
        }

        public Task<JournalEntry?> CancelAsync(int id)
        {
            return TransitionAsync(
                id,
                JournalVoucherStatus.Draft,
                JournalVoucherStatus.Cancelled,
                JournalVoucherAuditAction.Cancelled);
        }

        public async Task<JournalEntry?> ReverseAsync(int id, DateTime? reversalDate)
        {
            var entry = await GetExpectedStatusAsync(id, JournalVoucherStatus.Posted);
            if (entry == null)
            {
                return null;
            }

            if (entry.ReversalJournalVoucherId.HasValue)
            {
                throw new InvalidOperationException("This journal voucher has already been reversed.");
            }

            ValidateEntry(entry);

            var date = (reversalDate ?? DateTime.UtcNow).Date;
            var originalAudit = CreateAudit(JournalVoucherAuditAction.Reversed);
            var reversalAudit = CreateAudit(
                JournalVoucherAuditAction.ReversalCreated,
                $"Reversal of {entry.EntryNumber}.");

            return await _repository.ReverseAsync(id, date, originalAudit, reversalAudit);
        }

        private async Task<JournalEntry?> TransitionAsync(
            int id,
            JournalVoucherStatus expectedStatus,
            JournalVoucherStatus targetStatus,
            JournalVoucherAuditAction action,
            string? details = null)
        {
            if (await GetExpectedStatusAsync(id, expectedStatus) == null)
            {
                return null;
            }

            return await _repository.TransitionAsync(
                id,
                expectedStatus,
                targetStatus,
                CreateAudit(action, details));
        }

        private async Task<JournalEntry?> GetExpectedStatusAsync(int id, JournalVoucherStatus expectedStatus)
        {
            var entry = await _repository.GetByIdAsync(id);
            if (entry != null && entry.Status != expectedStatus)
            {
                throw new InvalidOperationException(
                    $"A journal voucher in {entry.Status} status cannot perform this action.");
            }

            return entry;
        }

        private static JournalVoucherAudit CreateAudit(JournalVoucherAuditAction action, string? details = null)
        {
            return new JournalVoucherAudit
            {
                Action = action,
                OccurredAtUtc = DateTime.UtcNow,
                Details = details
            };
        }

        private static void ValidateEntry(JournalEntry entry)
        {
            ArgumentNullException.ThrowIfNull(entry);

            if (entry.Lines == null || entry.Lines.Count < 2)
            {
                throw new ArgumentException("A journal voucher must contain at least two lines.", nameof(entry));
            }

            if (entry.Lines.Any(line =>
                    line.Debit < 0 ||
                    line.Credit < 0 ||
                    (line.Debit > 0) == (line.Credit > 0)))
            {
                throw new ArgumentException(
                    "Each journal line must have either a positive debit or a positive credit, but not both.",
                    nameof(entry));
            }

            var totalDebits = entry.Lines.Sum(line => line.Debit);
            var totalCredits = entry.Lines.Sum(line => line.Credit);

            if (totalDebits != totalCredits)
            {
                throw new ArgumentException("Total debits must equal total credits.", nameof(entry));
            }
        }
    }
}
