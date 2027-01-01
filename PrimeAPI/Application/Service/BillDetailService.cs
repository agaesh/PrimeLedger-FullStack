using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeAPI.Application.DTOs.BillDetails;
using PrimeAPI.Application.DTOs.BillHeaders;
using PrimeLedger.Shared.Enums;
using System.Threading;

namespace PrimeAPI.Application.Service
{
    public class BillDetailService : IBillDetailService, IBillDetailFactory
    {
        private readonly IBillDetailRepository _repository;
        private readonly IBillHeaderRepository _billHeaderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IProductMetadataRepository _productMetadataRepository;
        private readonly IProductUomRepository _productUomRepository;
        private readonly ITaxTreatmentRepository _taxRepository;
        private readonly IGLAccountRepository _accountRepository;

        public BillDetailService(
            IBillDetailRepository repository,
            IBillHeaderRepository billHeaderRepository,
            IProductRepository productRepository,
            IProductMetadataRepository productMetadataRepository,
            IProductUomRepository productUomRepository,
            ITaxTreatmentRepository taxRepository,
            IGLAccountRepository accountRepository)
        {
            _repository = repository;
            _billHeaderRepository = billHeaderRepository;
            _productRepository = productRepository;
            _productMetadataRepository = productMetadataRepository;
            _productUomRepository = productUomRepository;
            _taxRepository = taxRepository;
            _accountRepository = accountRepository;
        }

        public async Task<BillDetailDto?> GetByIdAsync(int id) =>
            ToDto(await _repository.GetByIdAsync(id));

        public async Task<(IReadOnlyList<BillDetailDto> Items, int TotalRecords)> GetByDocIdAsync(int docId, int pageNumber, int pageSize)
        {
            if (docId <= 0) throw new ArgumentOutOfRangeException(nameof(docId));
            if (pageNumber < 1) throw new ArgumentOutOfRangeException(nameof(pageNumber));
            if (pageSize < 1) throw new ArgumentOutOfRangeException(nameof(pageSize));
            var records = await _repository.GetByDocIdAsync(docId, pageNumber, pageSize);
            var totalRecords = await _repository.GetTotalByDocIdAsync(docId);
            return (records.Select(ToDto).Cast<BillDetailDto>().ToList(), totalRecords);
        }

        public async Task<int> AddAsync(CreateBillDetailDto dto)
        {
            Validate(dto.DocId, dto.DocType, dto.RefType, dto.RefId, dto.RefDetailId, dto.Quantity, dto.Amount, dto.DiscountRate, dto.Description, dto.Remarks);
            var header = await GetAndValidateHeaderAsync(dto.DocId, dto.DocumentType);
            var detail = await BuildForHeaderAsync(ToHeaderDetailDto(dto), header);
            detail.DocType = NormalizeOptionalText(dto.DocType, 50);
            header.BillDetails.Add(detail);
            BillFinancialCalculator.RecalculateHeader(header);
            header.UpdatedAt = DateTime.UtcNow;
            return (await _repository.AddAsync(detail)).Id;
        }

        public async Task<BillDetail> BuildForHeaderAsync(CreateBillHeaderDetailDto dto, BillHeader header)
        {
            Validate(1, null, dto.RefType, dto.RefId, dto.RefDetailId, dto.Quantity, dto.Amount, dto.DiscountRate, dto.Description, dto.Remarks);
            await ValidateReferencesAsync(dto.ProductId, dto.ProductUomId, dto.UomId, dto.TaxId, dto.AccountId, CancellationToken.None);
            await ValidateSourceReferenceAsync(header.DocumentType, dto.RefId, dto.RefType, dto.RefDetailId);

            var productUom = await _productUomRepository.GetByIdAsync(dto.ProductUomId);
            if (productUom == null || !productUom.IsActive)
                throw new InvalidOperationException("The selected product UOM is missing or inactive.");

            var taxRate = dto.TaxId.HasValue
                ? (await _taxRepository.GetByIdAsync(dto.TaxId.Value))!.TaxRate
                : 0m;
            var detail = new BillDetail
            {
                DocId = header.Id,
                DocumentType = header.DocumentType,
                RefId = dto.RefId,
                RefType = dto.RefType,
                RefDetailId = dto.RefDetailId,
                ProductId = dto.ProductId,
                ProductUomId = dto.ProductUomId,
                UomId = dto.UomId,
                TaxId = dto.TaxId,
                AccountId = dto.AccountId,
                UomQuantity = RoundQuantity(productUom.ConversionFactor, 6),
                Quantity = RoundQuantity(dto.Quantity, 4),
                Description = dto.Description?.Trim(),
                Remarks = dto.Remarks?.Trim(),
                Amount = RoundMoney(dto.Amount),
                DiscountRate = RoundQuantity(dto.DiscountRate, 4),
                TaxRate = RoundQuantity(taxRate, 4),
                CreatedAt = DateTime.UtcNow,
                BillHeader = header
            };
            BillFinancialCalculator.RecalculateLine(detail, header.LineAmountTypes);
            return detail;
        }

        public async Task UpdateAsync(UpdateBillDetailDto dto)
        {
            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException($"Bill detail {dto.Id} was not found.");
            Validate(dto.DocId, dto.DocType, dto.RefType, dto.RefId, dto.RefDetailId, dto.Quantity, dto.Amount, dto.DiscountRate, dto.Description, dto.Remarks);
            if (existing.DocId != dto.DocId || existing.DocumentType != dto.DocumentType)
                throw new InvalidOperationException("A bill detail cannot be moved to another document.");
            await ValidateReferencesAsync(dto.ProductId, dto.ProductUomId, dto.UomId, dto.TaxId, dto.AccountId, CancellationToken.None);
            var header = await GetAndValidateHeaderAsync(existing.DocId, existing.DocumentType);
            await ValidateSourceReferenceAsync(header.DocumentType, dto.RefId, dto.RefType, dto.RefDetailId);
            var configChanged = existing.ProductId != dto.ProductId ||
                                existing.ProductUomId != dto.ProductUomId ||
                                existing.UomId != dto.UomId;

            if (configChanged)
            {
                var productUom = await _productUomRepository.GetByIdAsync(dto.ProductUomId);
                if (productUom == null || !productUom.IsActive)
                    throw new InvalidOperationException("The selected product UOM is missing or inactive.");
                existing.UomQuantity = RoundQuantity(productUom.ConversionFactor, 6);
            }

            var taxRate = dto.TaxId.HasValue
                ? (await _taxRepository.GetByIdAsync(dto.TaxId.Value))!.TaxRate
                : 0m;

            existing.DocId = dto.DocId;
            existing.DocType = NormalizeOptionalText(dto.DocType, 50);
            existing.RefType = dto.RefType;
            existing.RefId = dto.RefId;
            existing.RefDetailId = dto.RefDetailId;
            existing.ProductId = dto.ProductId;
            existing.ProductUomId = dto.ProductUomId;
            existing.UomId = dto.UomId;
            existing.TaxId = dto.TaxId;
            existing.AccountId = dto.AccountId;
            existing.Quantity = RoundQuantity(dto.Quantity, 4);
            existing.Amount = RoundMoney(dto.Amount);
            existing.DiscountRate = RoundQuantity(dto.DiscountRate, 4);
            existing.TaxRate = RoundQuantity(taxRate, 4);
            existing.Description = dto.Description?.Trim();
            existing.Remarks = dto.Remarks?.Trim();
            existing.UpdatedAt = DateTime.UtcNow;
            BillFinancialCalculator.RecalculateLine(existing, header.LineAmountTypes);
            header.UpdatedAt = DateTime.UtcNow;
            BillFinancialCalculator.RecalculateHeader(header);
            await _repository.UpdateAsync(existing);
        }

        public Task SoftDeleteAsync(int id) => _repository.SoftDeleteAsync(id);

        private async Task ValidateReferencesAsync(int productId, int productUomId, int uomId, int? taxId, int? accountId,CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
            if (product == null)
                throw new InvalidOperationException("The selected product does not exist.");
            if (!product.IsActive)
                throw new InvalidOperationException("The selected product is inactive.");
            var uom = await _productMetadataRepository.GetByIdAsync(uomId);
            if (uom == null || uom.type != Codetype.UOM || uom.isDeleted == true)
                throw new InvalidOperationException("The selected UOM does not exist.");
            if (uom.Status != StatusEnum.ACTIVE)
                throw new InvalidOperationException("The selected UOM is inactive.");

            var productUom = await _productUomRepository.GetByIdAsync(productUomId);
            if (productUom == null) throw new InvalidOperationException("The selected product UOM does not exist.");
            if (!productUom.IsActive) throw new InvalidOperationException("The selected product UOM is inactive.");
            if (productUom.ProductId != productId || productUom.UomId != uomId)
                throw new InvalidOperationException("The selected product UOM does not belong to the selected product and UOM.");
            if (productUom.ConversionFactor <= 0)
                throw new InvalidOperationException("The UOM conversion factor must be greater than zero.");

            if (taxId.HasValue)
            {
                var tax = await _taxRepository.GetByIdAsync(taxId.Value);
                if (tax == null) throw new InvalidOperationException("The selected tax treatment does not exist.");
                if (tax.TaxRate < 0 || tax.TaxRate > 100)
                    throw new InvalidOperationException("The selected tax treatment has an invalid tax rate.");
            }

            if (accountId.HasValue)
            {
                var account = await _accountRepository.GetByIdAsync(accountId.Value);
                if (account == null) throw new InvalidOperationException("The selected account does not exist.");
                if (!account.IsActive || !account.AllowPosting)
                    throw new InvalidOperationException("The selected account is inactive or not posting-enabled.");
            }
        }

        private async Task<BillHeader> GetAndValidateHeaderAsync(int docId, DocumentType documentType)
        {
            var header = await _billHeaderRepository.GetByIdAsync(docId);
            if (header == null) throw new InvalidOperationException($"Bill header {docId} was not found.");
            if (header.DocumentType != documentType)
                throw new InvalidOperationException("The bill detail document type does not match its header.");
            return header;
        }

        private async Task ValidateSourceReferenceAsync(
            DocumentType targetDocumentType,
            int? refId,
            DocumentType? refType,
            int? refDetailId)
        {
            if (refId.HasValue != refType.HasValue)
                throw new InvalidOperationException("RefId and RefType must either both be supplied or both be empty.");
            if (!refId.HasValue)
            {
                if (refDetailId.HasValue)
                    throw new InvalidOperationException("RefDetailId requires RefId and RefType.");
                return;
            }

            if (!DocumentConversionRules.IsAllowed(targetDocumentType, refType))
                throw new InvalidOperationException($"The document conversion from {refType} to {targetDocumentType} is not allowed.");

            var sourceHeader = await _billHeaderRepository.GetByIdAsync(refId.Value);
            if (sourceHeader == null)
                throw new InvalidOperationException($"Source bill header {refId.Value} was not found.");
            if (sourceHeader.DocumentType != refType)
                throw new InvalidOperationException("RefType does not match the source bill header document type.");

            if (refDetailId.HasValue)
            {
                var sourceDetail = await _repository.GetByIdAsync(refDetailId.Value);
                if (sourceDetail == null)
                    throw new InvalidOperationException($"Source bill detail {refDetailId.Value} was not found.");
                if (sourceDetail.DocId != refId.Value || sourceDetail.DocumentType != refType)
                    throw new InvalidOperationException("RefDetailId does not belong to the referenced source document.");
            }
        }

        private static CreateBillHeaderDetailDto ToHeaderDetailDto(CreateBillDetailDto dto) => new()
        {
            ProductId = dto.ProductId,
            ProductUomId = dto.ProductUomId,
            UomId = dto.UomId,
            TaxId = dto.TaxId,
            AccountId = dto.AccountId,
            RefId = dto.RefId,
            RefType = dto.RefType,
            RefDetailId = dto.RefDetailId,
            Quantity = dto.Quantity,
            Amount = dto.Amount,
            DiscountRate = dto.DiscountRate,
            Description = dto.Description,
            Remarks = dto.Remarks
        };

        private static void Validate(int docId, string? docType, DocumentType? refType, int? refId, int? refDetailId, decimal quantity, decimal amount, decimal discountRate, string? description, string? remarks)
        {
            if (docId <= 0) throw new InvalidOperationException("DocId must be greater than zero.");
            if (quantity <= 0) throw new InvalidOperationException("Quantity must be greater than zero.");
            if (amount < 0) throw new InvalidOperationException("Amount cannot be negative.");
            if (discountRate < 0 || discountRate > 100) throw new InvalidOperationException("DiscountRate must be between 0 and 100.");
            if (description?.Length > 500) throw new InvalidOperationException("Description cannot exceed 500 characters.");
            if (remarks?.Length > 1000) throw new InvalidOperationException("Remarks cannot exceed 1000 characters.");
            if (docType?.Length > 50) throw new InvalidOperationException("DocType cannot exceed 50 characters.");
            if (refId.HasValue && refId.Value <= 0) throw new InvalidOperationException("RefId must be greater than zero.");
            if (refDetailId.HasValue && refDetailId.Value <= 0) throw new InvalidOperationException("RefDetailId must be greater than zero.");
            if (refType.HasValue && !Enum.IsDefined(refType.Value)) throw new InvalidOperationException("RefType is invalid.");
            if (refId.HasValue != refType.HasValue)
                throw new InvalidOperationException("RefId and RefType must either both be supplied or both be empty.");
            if (refDetailId.HasValue && !refId.HasValue)
                throw new InvalidOperationException("RefDetailId requires RefId and RefType.");
        }

        private static decimal RoundMoney(decimal value) =>
            decimal.Round(value, 4, MidpointRounding.AwayFromZero);

        private static decimal RoundQuantity(decimal value, int places) =>
            decimal.Round(value, places, MidpointRounding.AwayFromZero);

        private static string? NormalizeOptionalText(string? value, int maxLength)
        {
            if (value == null) return null;
            var trimmed = value.Trim();
            if (trimmed.Length > maxLength)
                throw new InvalidOperationException($"Text cannot exceed {maxLength} characters.");
            return trimmed.Length == 0 ? null : trimmed;
        }

        private static BillDetailDto? ToDto(BillDetail? detail) =>
            detail == null ? null : BillDetailMapper.ToDto(detail);
    }
}
