using System.ComponentModel.DataAnnotations;

namespace PrimeAPI.Application.DTOs.ProductMetadata
{
    public class MetadataLookUpDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Code is required.")]
        [StringLength(50, ErrorMessage = "Code cannot exceed 50 characters.")]
        public string Code { get; set; } = string.Empty;

        [StringLength(255, ErrorMessage = "Description cannot exceed 255 characters.")]
        public string Description { get; set; } = string.Empty;
    }
}