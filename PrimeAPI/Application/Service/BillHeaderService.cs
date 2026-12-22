using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Application.DTOs.BillDetails;
using PrimeAPI.Application.DTOs.BillHeaders;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Service
{
    public sealed class BillHeaderService : IBillHeaderService
    {
        private readonly IBillHeaderRepository _repository;
        private readonly IBillDetailFactory _detailFactory;
        private readonly IDebtorRepository _debtorRepository;
        private readonly ICreditorRepository _creditorRepository;

        public BillHeaderService(
            IBillHeaderRepository repository,
            IBillDetailFactory detailFactory,
            IDebtorRepository debtorRepository,
            ICreditorRepository creditorRepository)
        {
            _repository = repository;
            _detailFactory = detailFactory;
            _debtorRepository = debtorRepository;
            _creditorRepository = creditorRepository;
        }

        public async Task<BillHeaderResponseDto?> GetByIdAsync(int id) =>
            ToResponseDto(await _repository.GetByIdAsync(id));

        public async Task<(IReadOnlyList<BillHeaderListDto> Items, int TotalRecords)> GetAllAsync(
            int pageNumber, int pageSize, DocumentType? documentType)
        {
            ValidatePagination(pageNumber, pageSize);
            if (documentType.HasValue && !Enum.IsDefined(documentType.Value))
                throw new ArgumentOutOfRangeException(nameof(documentType));

            var headers = await _repository.GetAllAsync(pageNumber, pageSize, documentType);
            var totalRecords = await _repository.GetTotalRecordsAsync(documentType);
            return (headers.Select(ToListDto).ToList(), totalRecords);
        }

        public async Task<int> AddAsync(CreateBillHeaderDto dto)
        {
            Validate(dto.DocumentNumber, dto.DocumentType, dto.DocumentDate, dto.DueDate,
                dto.ContactId, dto.Status, dto.CurrencyCode, dto.ExchangeRate,
                dto.LineAmountTypes, dto.ReferenceNumber, dto.Remarks);
            if (dto.Details == null)
                throw new InvalidOperationException("Details cannot be null.");
            await ValidateContactAsync(dto.ContactId, dto.DocumentType);
            var documentNumber = dto.DocumentNumber.Trim();
            if (await _repository.DocumentNumberExistsAsync(documentNumber))
                throw new InvalidOperationException($"Document number '{documentNumber}' already exists.");

            var header = new BillHeader
            {
                DocumentNumber = documentNumber,
                DocumentType = dto.DocumentType,
                DocumentDate = dto.DocumentDate.Date,
                DueDate = dto.DueDate?.Date,
                ContactId = dto.ContactId,
                ReferenceNumber = Normalize(dto.ReferenceNumber),
                Status = dto.Status.Trim().ToUpperInvariant(),
                CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant(),
                ExchangeRate = dto.ExchangeRate,
                LineAmountTypes = dto.LineAmountTypes,
                Remarks = Normalize(dto.Remarks),
                CreatedAt = DateTime.UtcNow
            };

            foreach (var lineDto in dto.Details)
            {
                var detail = await _detailFactory.BuildForHeaderAsync(lineDto, header);
                header.BillDetails.Add(detail);
            }

            BillFinancialCalculator.RecalculateHeader(header);
            return (await _repository.AddAsync(header)).Id;
        }

        public async Task UpdateAsync(UpdateBillHeaderDto dto)
        {
            var header = await _repository.GetByIdAsync(dto.Id);
            if (header == null) throw new KeyNotFoundException($"Bill header {dto.Id} was not found.");
            Validate(dto.DocumentNumber, header.DocumentType, dto.DocumentDate, dto.DueDate,
                dto.ContactId, dto.Status, dto.CurrencyCode, dto.ExchangeRate,
                dto.LineAmountTypes, dto.ReferenceNumber, dto.Remarks);
            await ValidateContactAsync(dto.ContactId, header.DocumentType);
            var documentNumber = dto.DocumentNumber.Trim();
            if (await _repository.DocumentNumberExistsAsync(documentNumber, dto.Id))
                throw new InvalidOperationException($"Document number '{documentNumber}' already exists.");

            header.DocumentNumber = documentNumber;
            header.DocumentDate = dto.DocumentDate.Date;
            header.DueDate = dto.DueDate?.Date;
            header.ContactId = dto.ContactId;
            header.ReferenceNumber = Normalize(dto.ReferenceNumber);
            header.Status = dto.Status.Trim().ToUpperInvariant();
            header.CurrencyCode = dto.CurrencyCode.Trim().ToUpperInvariant();
            header.ExchangeRate = dto.ExchangeRate;
            header.LineAmountTypes = dto.LineAmountTypes;
            header.Remarks = Normalize(dto.Remarks);
            header.UpdatedAt = DateTime.UtcNow;

            foreach (var detail in header.BillDetails)
                BillFinancialCalculator.RecalculateLine(detail, header.LineAmountTypes);
            BillFinancialCalculator.RecalculateHeader(header);
            await _repository.UpdateAsync(header);
        }

        private async Task ValidateContactAsync(int contactId, DocumentType documentType)
        {
            var debtor = await _debtorRepository.GetByIdAsync(contactId);
            var creditor = await _creditorRepository.GetByIdAsync(contactId);
            var valid = documentType switch
            {
                DocumentType.PO => creditor is { IsActive: true },
                DocumentType.SO => debtor is { IsActive: true },
                DocumentType.INV => debtor is { IsActive: true } || creditor is { IsActive: true },
                _ => false
            };
            if (!valid)
                throw new InvalidOperationException("The selected contact does not exist or is inactive for this document type.");
        }

        private static void Validate(
            string documentNumber,
            DocumentType documentType,
            DateTime documentDate,
            DateTime? dueDate,
            int contactId,
            string status,
            string currencyCode,
            decimal exchangeRate,
            LineAmountTypes lineAmountTypes,
            string? referenceNumber,
            string? remarks)
        {
            if (string.IsNullOrWhiteSpace(documentNumber) || documentNumber.Trim().Length > 50)
                throw new InvalidOperationException("DocumentNumber is required and cannot exceed 50 characters.");
            if (!Enum.IsDefined(documentType))
                throw new InvalidOperationException("DocumentType is invalid.");
            if (documentDate == default)
                throw new InvalidOperationException("DocumentDate is required.");
            if (dueDate.HasValue && dueDate.Value.Date < documentDate.Date)
                throw new InvalidOperationException("DueDate cannot be earlier than DocumentDate.");
            if (contactId <= 0)
                throw new InvalidOperationException("ContactId must be greater than zero.");
            if (string.IsNullOrWhiteSpace(status) || status.Trim().Length > 20)
                throw new InvalidOperationException("Status is required and cannot exceed 20 characters.");
            if (string.IsNullOrWhiteSpace(currencyCode) || currencyCode.Trim().Length != 3)
                throw new InvalidOperationException("CurrencyCode must contain exactly three characters.");
            if (exchangeRate <= 0)
                throw new InvalidOperationException("ExchangeRate must be greater than zero.");
            if (!Enum.IsDefined(lineAmountTypes))
                throw new InvalidOperationException("LineAmountTypes is invalid.");
            if (referenceNumber?.Length > 100)
                throw new InvalidOperationException("ReferenceNumber cannot exceed 100 characters.");
            if (remarks?.Length > 1000)
                throw new InvalidOperationException("Remarks cannot exceed 1000 characters.");
        }

        private static void ValidatePagination(int pageNumber, int pageSize)
        {
            if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber));
            if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize));
        }

        private static string? Normalize(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static BillHeaderListDto ToListDto(BillHeader header) => new()
        {
            Id = header.Id,
            DocumentNumber = header.DocumentNumber,
            DocumentType = header.DocumentType,
            DocumentDate = header.DocumentDate,
            DueDate = header.DueDate,
            ContactId = header.ContactId,
            Status = header.Status,
            CurrencyCode = header.CurrencyCode,
            TotalAmount = header.TotalAmount
        };

        private static BillHeaderResponseDto? ToResponseDto(BillHeader? header) =>
            header == null ? null : new BillHeaderResponseDto
            {
                Id = header.Id,
                DocumentNumber = header.DocumentNumber,
                DocumentType = header.DocumentType,
                DocumentDate = header.DocumentDate,
                DueDate = header.DueDate,
                ContactId = header.ContactId,
                ReferenceNumber = header.ReferenceNumber,
                Status = header.Status,
                CurrencyCode = header.CurrencyCode,
                ExchangeRate = header.ExchangeRate,
                LineAmountTypes = header.LineAmountTypes,
                SubTotal = header.SubTotal,
                TotalDiscount = header.TotalDiscount,
                TotalTax = header.TotalTax,
                TotalAmount = header.TotalAmount,
                Remarks = header.Remarks,
                CreatedAt = header.CreatedAt,
                UpdatedAt = header.UpdatedAt,
                Details = header.BillDetails.Select(BillDetailMapper.ToDto).ToList(),
                POHeader = header.POHeader == null
                    ? null
                    : POHeaderService.ToResponseDto(header.POHeader)
            };
    }
}
