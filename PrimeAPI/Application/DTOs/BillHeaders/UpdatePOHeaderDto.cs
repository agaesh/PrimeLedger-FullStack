using System.ComponentModel.DataAnnotations;

namespace PrimeAPI.Application.DTOs.BillHeaders
{
    public sealed class UpdatePOHeaderDto
    {
        [Required]
        public int Id { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ExpectedArrivalDate { get; set; }
        [MaxLength(1000)]
        public string? DeliveryAddress { get; set; }
        [MaxLength(200)]
        public string? AttentionTo { get; set; }
        [MaxLength(30)]
        public string? Telephone { get; set; }
        [MaxLength(1000)]
        public string? DeliveryInstructions { get; set; }
    }
}
