using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Application.DTOs.BillHeaders;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Service
{
    public sealed class POHeaderService : IPOHeaderService
    {
        private readonly IPOHeaderRepository _repository;
        private readonly IBillHeaderRepository _billHeaderRepository;

        public POHeaderService(
            IPOHeaderRepository repository,
            IBillHeaderRepository billHeaderRepository)
        {
            _repository = repository;
            _billHeaderRepository = billHeaderRepository;
        }

        public async Task<POHeaderResponseDto?> GetByIdAsync(int id) =>
            ToResponseDto(await _repository.GetByIdAsync(id));

        public async Task<int> AddAsync(CreatePOHeaderDto dto)
        {
            var header = await _billHeaderRepository.GetByIdAsync(dto.BillHeaderId);
            if (header == null) throw new KeyNotFoundException($"Bill header {dto.BillHeaderId} was not found.");
            if (header.DocumentType != DocumentType.PO)
                throw new InvalidOperationException("POHeader can only be attached to a PO bill header.");
            if (await _repository.GetByBillHeaderIdAsync(dto.BillHeaderId) != null)
                throw new InvalidOperationException("A POHeader already exists for this bill header.");
            ValidateLengths(dto.DeliveryAddress, dto.AttentionTo, dto.Telephone, dto.DeliveryInstructions);

            var purchaseOrderHeader = new POHeader
            {
                BillHeaderId = header.Id,
                BillHeader = header,
                ExpectedDeliveryDate = dto.ExpectedDeliveryDate?.Date,
                ExpectedArrivalDate = dto.ExpectedArrivalDate?.Date,
                DeliveryAddress = Normalize(dto.DeliveryAddress),
                AttentionTo = Normalize(dto.AttentionTo),
                Telephone = Normalize(dto.Telephone),
                DeliveryInstructions = Normalize(dto.DeliveryInstructions)
            };
            return (await _repository.AddAsync(purchaseOrderHeader)).Id;
        }

        public async Task UpdateAsync(UpdatePOHeaderDto dto)
        {
            var header = await _repository.GetByIdAsync(dto.Id);
            if (header == null) throw new KeyNotFoundException($"Purchase order header {dto.Id} was not found.");
            ValidateLengths(dto.DeliveryAddress, dto.AttentionTo, dto.Telephone, dto.DeliveryInstructions);
            header.ExpectedDeliveryDate = dto.ExpectedDeliveryDate?.Date;
            header.ExpectedArrivalDate = dto.ExpectedArrivalDate?.Date;
            header.DeliveryAddress = Normalize(dto.DeliveryAddress);
            header.AttentionTo = Normalize(dto.AttentionTo);
            header.Telephone = Normalize(dto.Telephone);
            header.DeliveryInstructions = Normalize(dto.DeliveryInstructions);
            await _repository.UpdateAsync(header);
        }

        public static POHeaderResponseDto? ToResponseDto(POHeader? header) =>
            header == null ? null : new POHeaderResponseDto
        {
            Id = header.Id,
            BillHeaderId = header.BillHeaderId,
            ExpectedDeliveryDate = header.ExpectedDeliveryDate,
            ExpectedArrivalDate = header.ExpectedArrivalDate,
            DeliveryAddress = header.DeliveryAddress,
            AttentionTo = header.AttentionTo,
            Telephone = header.Telephone,
            DeliveryInstructions = header.DeliveryInstructions
        };

        private static void ValidateLengths(string? address, string? attentionTo, string? telephone, string? instructions)
        {
            if (address?.Length > 1000) throw new InvalidOperationException("DeliveryAddress cannot exceed 1000 characters.");
            if (attentionTo?.Length > 200) throw new InvalidOperationException("AttentionTo cannot exceed 200 characters.");
            if (telephone?.Length > 30) throw new InvalidOperationException("Telephone cannot exceed 30 characters.");
            if (instructions?.Length > 1000) throw new InvalidOperationException("DeliveryInstructions cannot exceed 1000 characters.");
        }

        private static string? Normalize(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    }
}
