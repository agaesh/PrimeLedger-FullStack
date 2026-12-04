namespace PrimeAPI.API.DTOs
{
    public class JournalEntryResponseDto
    {
        public int Id { get; set; }

        public string EntryNumber { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string Description { get; set; } = string.Empty;

        public JournalVoucherStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public DateTime? PostedAt { get; set; }

        public int? ReversalJournalVoucherId { get; set; }

        public int? ReversedJournalVoucherId { get; set; }

        public List<JournalEntryLineResponseDto> Lines { get; set; } = new();
    }
}
