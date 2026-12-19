using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PrimeAPI.Application.Interface;
using PrimeAPI.Infrasfructure;
using System.Data;

namespace PrimeAPI.Infrastructure.Repositories
{
    public class JournalEntryRepository : IJournalEntryRepository
    {
        private readonly AppDbContext _context;

        public JournalEntryRepository(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<JournalEntry?> GetByIdAsync(int id)
        {
            return await _context.JournalEntries
                .Include(entry => entry.Lines)
                .FirstOrDefaultAsync(entry => entry.Id == id);
        }

        public async Task<List<JournalEntry>> GetAllAsync(int pageNumber, int pageSize)
        {
            return await _context.JournalEntries
                .AsNoTracking()
                .Include(entry => entry.Lines)
                .OrderByDescending(entry => entry.Date)
                .ThenByDescending(entry => entry.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public Task<int> GetTotalCountAsync()
        {
            return _context.JournalEntries.CountAsync();
        }

        public Task<List<JournalVoucherAudit>> GetAuditTrailAsync(int id)
        {
            return _context.JournalVoucherAudits
                .Where(audit => audit.JournalEntryId == id)
                .OrderBy(audit => audit.OccurredAtUtc)
                .ThenBy(audit => audit.Id)
                .ToListAsync();
        }

        public async Task<int> AddAsync(JournalEntry entry, JournalVoucherAudit audit)
        {
            var transaction = await BeginTransactionAsync();

            try
            {
                entry.EntryNumber = await GetNextEntryNumberAsync(DateTime.UtcNow.Year);
                entry.AuditTrail.Add(audit);
                _context.JournalEntries.Add(entry);
                await _context.SaveChangesAsync();

                await CommitTransactionAsync(transaction);

                return entry.Id;
            }
            catch
            {
                await RollbackTransactionAsync(transaction);
                throw;
            }
            finally
            {
                await DisposeTransactionAsync(transaction);
            }
        }

        private async Task<string> GetNextEntryNumberAsync(int year)
        {
            var prefix = $"JV-{year}-";
            var lastEntryNumber = await _context.JournalEntries
                .Where(entry => entry.EntryNumber.StartsWith(prefix))
                .OrderByDescending(entry => entry.EntryNumber)
                .Select(entry => entry.EntryNumber)
                .FirstOrDefaultAsync();

            var sequence = 1;
            if (lastEntryNumber != null)
            {
                var suffix = lastEntryNumber.Substring(prefix.Length);
                if (suffix.Length != 7 || !int.TryParse(suffix, out var lastSequence))
                {
                    throw new InvalidOperationException(
                        $"Journal entry number '{lastEntryNumber}' does not match the expected JV format.");
                }

                if (lastSequence >= 9_999_999)
                {
                    throw new InvalidOperationException(
                        $"The journal entry number sequence for {year} has reached its limit.");
                }

                sequence = lastSequence + 1;
            }

            return $"{prefix}{sequence:D7}";
        }

    public async Task<bool> UpdateDraftAsync(int id, JournalEntry entry, JournalVoucherAudit audit)
        {
        var transaction = await BeginTransactionAsync();

        try
        {
            var existingEntry = await _context.JournalEntries
                .Include(existing => existing.Lines)
                .FirstOrDefaultAsync(existing => existing.Id == id);

            if (existingEntry == null)
                {
                return false;
            }

            EnsureDraft(existingEntry);
            existingEntry.Date = entry.Date;
            existingEntry.Description = entry.Description;
            existingEntry.UpdatedAt = audit.OccurredAtUtc;

            _context.JournalEntryLines.RemoveRange(existingEntry.Lines);
            existingEntry.Lines = entry.Lines
                .Select(line => new JournalEntryLine
                {
                    JournalEntryId = id,
                    AccountId = line.AccountId,
                    ReferenceType = line.ReferenceType,
                    ReferenceId = line.ReferenceId,
                    Debit = line.Debit,
                    Credit = line.Credit
                })
                .ToList();

            audit.JournalEntryId = id;
            _context.JournalVoucherAudits.Add(audit);
            await _context.SaveChangesAsync();
            await CommitTransactionAsync(transaction);

            return true;
        }
        catch
        {
            await RollbackTransactionAsync(transaction);
            throw;
        }
        finally
        {
            await DisposeTransactionAsync(transaction);
        }
        }

    public async Task<bool> DeleteDraftAsync(int id)
        {
        var transaction = await BeginTransactionAsync();

        try
            {
            var entry = await _context.JournalEntries
                .FirstOrDefaultAsync(entry => entry.Id == id);

            if (entry == null)
            {
                return false;
            }

            EnsureDraft(entry);
                _context.JournalEntries.Remove(entry);
                await _context.SaveChangesAsync();

            await CommitTransactionAsync(transaction);
            return true;
        }
        catch
        {
            await RollbackTransactionAsync(transaction);
            throw;
        }
        finally
        {
            await DisposeTransactionAsync(transaction);
            }
        }

    public Task<JournalEntry?> SubmitAsync(int id, JournalVoucherAudit audit)
    {
        return TransitionAsyncCore(
            id,
            JournalVoucherStatus.Draft,
            JournalVoucherStatus.Submitted,
            audit,
            null,
            entry => entry.ValidateForPosting());
    }

    public Task<JournalEntry?> TransitionAsync(
        int id,
        JournalVoucherStatus expectedStatus,
        JournalVoucherStatus targetStatus,
        JournalVoucherAudit audit,
        DateTime? postedAt = null)
    {
        return TransitionAsyncCore(id, expectedStatus, targetStatus, audit, postedAt, null);
    }

    private async Task<JournalEntry?> TransitionAsyncCore(
        int id,
        JournalVoucherStatus expectedStatus,
        JournalVoucherStatus targetStatus,
        JournalVoucherAudit audit,
        DateTime? postedAt,
        Action<JournalEntry>? validate)
    {
        var transaction = await BeginTransactionAsync();

        try
        {
            var entry = await _context.JournalEntries
                .Include(existing => existing.Lines)
                .FirstOrDefaultAsync(existing => existing.Id == id);

            if (entry == null)
            {
                return null;
            }

            if (entry.Status != expectedStatus)
            {
                throw new InvalidOperationException(
                    $"A journal voucher in {entry.Status} status cannot perform this action.");
            }

            // Validate the loaded entry before changing its status within this transaction.
            validate?.Invoke(entry);

            entry.Status = targetStatus;
            entry.UpdatedAt = audit.OccurredAtUtc;
            if (targetStatus == JournalVoucherStatus.Posted)
            {
                entry.PostedAt = postedAt ?? audit.OccurredAtUtc;
            }

            audit.JournalEntryId = id;
            _context.JournalVoucherAudits.Add(audit);
            await _context.SaveChangesAsync();
            await CommitTransactionAsync(transaction);

            return entry;
        }
        catch
        {
            await RollbackTransactionAsync(transaction);
            throw;
        }
        finally
        {
            await DisposeTransactionAsync(transaction);
        }
    }

    public async Task<JournalEntry?> ReverseAsync(
        int id,
        DateTime reversalDate,
        JournalVoucherAudit originalAudit,
        JournalVoucherAudit reversalAudit)
    {
        var transaction = await BeginTransactionAsync();

        try
        {
            var original = await _context.JournalEntries
                .Include(entry => entry.Lines)
                .FirstOrDefaultAsync(entry => entry.Id == id);

            if (original == null)
            {
                return null;
            }

            if (original.Status != JournalVoucherStatus.Posted)
            {
                throw new InvalidOperationException(
                    $"Only a posted journal voucher can be reversed; current status is {original.Status}.");
            }

            if (original.ReversalJournalVoucherId.HasValue)
            {
                throw new InvalidOperationException("This journal voucher has already been reversed.");
            }

            var reversal = new JournalEntry
            {
                EntryNumber = await GetNextEntryNumberAsync(DateTime.UtcNow.Year),
                Date = reversalDate,
                Description = $"Reversal of {original.EntryNumber}: {original.Description}",
                Status = JournalVoucherStatus.Posted,
                CreatedAt = reversalAudit.OccurredAtUtc,
                UpdatedAt = reversalAudit.OccurredAtUtc,
                PostedAt = reversalAudit.OccurredAtUtc,
                ReversedJournalVoucherId = original.Id,
                Lines = original.Lines.Select(line => new JournalEntryLine
                {
                    AccountId = line.AccountId,
                    ReferenceType = line.ReferenceType,
                    ReferenceId = line.ReferenceId,
                    Debit = line.Credit,
                    Credit = line.Debit
                }).ToList()
            };
            reversal.AuditTrail.Add(reversalAudit);

            _context.JournalEntries.Add(reversal);
            await _context.SaveChangesAsync();

            original.Status = JournalVoucherStatus.Reversed;
            original.ReversalJournalVoucherId = reversal.Id;
            original.UpdatedAt = originalAudit.OccurredAtUtc;
            originalAudit.JournalEntryId = original.Id;
            originalAudit.Details = $"Reversed by journal voucher {reversal.EntryNumber}.";
            _context.JournalVoucherAudits.Add(originalAudit);
            await _context.SaveChangesAsync();
            await CommitTransactionAsync(transaction);

            return reversal;
        }
        catch
        {
            await RollbackTransactionAsync(transaction);
            throw;
        }
        finally
        {
            await DisposeTransactionAsync(transaction);
        }
    }

    private static void EnsureDraft(JournalEntry entry)
    {
        if (entry.Status != JournalVoucherStatus.Draft)
        {
            throw new InvalidOperationException(
                $"A journal voucher in {entry.Status} status cannot be edited or deleted.");
        }
    }

    private async Task<IDbContextTransaction?> BeginTransactionAsync()
    {
        return _context.Database.IsRelational()
            ? await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable)
            : null;
    }

    private static async Task CommitTransactionAsync(IDbContextTransaction? transaction)
    {
        if (transaction != null)
        {
            await transaction.CommitAsync();
        }
    }

    private static async Task RollbackTransactionAsync(IDbContextTransaction? transaction)
    {
        if (transaction != null)
        {
            await transaction.RollbackAsync();
        }
    }

    private static async Task DisposeTransactionAsync(IDbContextTransaction? transaction)
    {
        if (transaction != null)
        {
            await transaction.DisposeAsync();
        }
    }
}
    }