namespace PrimeAPI.API.DTOs
{
    public class JournalVoucherAuditDto
    {
        public int Id { get; set; }

        public JournalVoucherAuditAction Action { get; set; }

        public DateTime OccurredAtUtc { get; set; }

        public string? ActorId { get; set; }

        public string? Details { get; set; }
    }
}
