namespace PrimeAPI.Application.DTOs.BillHeaders
{
    public sealed class POHeaderResponseDto
    {
        public int Id { get; set; }
        public int BillHeaderId { get; set; }
        public DateTime? ExpectedDeliveryDate { get; set; }
        public DateTime? ExpectedArrivalDate { get; set; }
        public string? DeliveryAddress { get; set; }
        public string? AttentionTo { get; set; }
        public string? Telephone { get; set; }
        public string? DeliveryInstructions { get; set; }
    }
}
