using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

public class JournalVoucherAudit
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(JournalEntry))]
    public int JournalEntryId { get; set; }

    [JsonIgnore]
    public virtual JournalEntry? JournalEntry { get; set; }

    public JournalVoucherAuditAction Action { get; set; }

    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;

    [MaxLength(200)]
    public string? ActorId { get; set; }

    public string? Details { get; set; }
}
