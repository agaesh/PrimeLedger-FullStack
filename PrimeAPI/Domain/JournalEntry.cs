using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using PrimeAPI.Domain;

public enum JournalVoucherStatus
{
    Draft = 1,
    Submitted = 2,
    Approved = 3,
    Posted = 4,
    Reversed = 5,
    Rejected = 6,
    Cancelled = 7
}

public enum JournalVoucherAuditAction
{
    Created = 1,
    Updated = 2,
    Submitted = 3,
    Approved = 4,
    Rejected = 5,
    ReturnedToDraft = 6,
    Posted = 7,
    Reversed = 8,
    Cancelled = 9,
    ReversalCreated = 10
}

public class JournalEntry
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(15)]
    [Column("entry_number")]
    public string EntryNumber { get; set; } = string.Empty;

    [Column("date")]
    public DateTime Date { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Column("status")]
    public JournalVoucherStatus Status { get; set; } = JournalVoucherStatus.Draft;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Column("posted_at")]
    public DateTime? PostedAt { get; set; }

    [Column("reversal_journal_voucher_id")]
    public int? ReversalJournalVoucherId { get; set; }

    [JsonIgnore]
    public virtual JournalEntry? ReversalJournalVoucher { get; set; }

    [Column("reversed_journal_voucher_id")]
    public int? ReversedJournalVoucherId { get; set; }

    [JsonIgnore]
    public virtual JournalEntry? ReversedJournalVoucher { get; set; }

    [Timestamp]
    [Column("row_version")]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    [JsonIgnore]
    public virtual ICollection<JournalEntryLine> Lines { get; set; } = new List<JournalEntryLine>();

    [JsonIgnore]
    public virtual ICollection<JournalVoucherAudit> AuditTrail { get; set; } = new List<JournalVoucherAudit>();

    public void ValidateForPosting()
    {
        if (Lines == null || Lines.Count < 2)
        {
            throw new ArgumentException("A journal voucher must contain at least two lines.", "entry");
        }

        if (Lines.Any(line =>
                line.Debit < 0 ||
                line.Credit < 0 ||
                (line.Debit > 0) == (line.Credit > 0)))
        {
            throw new ArgumentException(
                "Each journal line must have either a positive debit or a positive credit, but not both.",
                "entry");
        }

        var totalDebits = Lines.Sum(line => line.Debit);
        var totalCredits = Lines.Sum(line => line.Credit);

        if (totalDebits != totalCredits)
        {
            throw new ArgumentException("Total debits must equal total credits.", "entry");
        }
    }
}