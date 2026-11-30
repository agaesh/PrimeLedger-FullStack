using System.ComponentModel.DataAnnotations;

namespace PrimeAPI.API.DTOs
{
    public class JournalEntryRequestDto
    {
        public DateTime Date { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public List<JournalEntryLineRequestDto> Lines { get; set; } = new();
    }
}
