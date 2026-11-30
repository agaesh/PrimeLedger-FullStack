namespace PrimeAPI.API.DTOs
{
    public class JournalEntryLineResponseDto
    {
        public int Id { get; set; }

        public int AccountId { get; set; }

        public string? ReferenceType { get; set; }

        public int? ReferenceId { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }
    }
}
