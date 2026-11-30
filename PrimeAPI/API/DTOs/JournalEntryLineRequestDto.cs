using System.ComponentModel.DataAnnotations;

namespace PrimeAPI.API.DTOs
{
    public class JournalEntryLineRequestDto
    {
        [Range(1, int.MaxValue)]
        public int AccountId { get; set; }

        public string? ReferenceType { get; set; }

        public int? ReferenceId { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }
    }
}
