using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeLedger.Shared.DTO.BillDetails;

namespace PrimeAPI.Application.Service
{
    public class BillDetailService : IBillDetailService
    {
        private readonly IBillDetailRepository _repository;
        private readonly IProductMetadataRepository _productRepository;
        private readonly ITaxTreatmentRepository _taxRepository;
        private readonly IGLAccountRepository _accountRepository;
        private readonly IUomRepository _uomRepository;

        public BillDetailService(
            IBillDetailRepository repository,
            IProductMetadataRepository productRepository,
            ITaxTreatmentRepository taxRepository,
            IGLAccountRepository accountRepository,
            IUomRepository uomRepository)
        {
            _repository = repository;
            _productRepository = productRepository;
            _taxRepository = taxRepository;
            _accountRepository = accountRepository;
            _uomRepository = uomRepository;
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
            Validate(dto.DocId, dto.DocType, dto.RefType, dto.RefId, dto.Quantity, dto.Amount, dto.DiscountRate, dto.Description, dto.Remarks);
            await ValidateReferencesAsync(dto.ProductId, dto.ProductUomId, dto.UomId, dto.TaxId, dto.AccountId);

            var productUom = await _uomRepository.GetProductUomAsync(dto.ProductUomId);
            if (productUom == null) throw new InvalidOperationException("The selected product UOM does not exist.");
            if (!productUom.IsActive) throw new InvalidOperationException("The selected product UOM is inactive.");

            var taxRate = dto.TaxId.HasValue
                ? (await _taxRepository.GetByIdAsync(dto.TaxId.Value))!.TaxRate
                : 0m;

            var detail = new BillDetail
            {
                DocId = dto.DocId,
                DocType = NormalizeOptionalText(dto.DocType, 50),
                DocumentType = dto.DocumentType,
                RefType = NormalizeOptionalText(dto.RefType, 50),
                RefId = dto.RefId,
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
                CreatedAt = DateTime.UtcNow
            };
            ApplyCalculations(detail);
            return (await _repository.AddAsync(detail)).Id;
        }

        public async Task UpdateAsync(UpdateBillDetailDto dto)
        {
            var existing = await _repository.GetByIdAsync(dto.Id);
            if (existing == null) throw new KeyNotFoundException($"Bill detail {dto.Id} was not found.");
            Validate(dto.DocId, dto.DocType, dto.RefType, dto.RefId, dto.Quantity, dto.Amount, dto.DiscountRate, dto.Description, dto.Remarks);
            await ValidateReferencesAsync(dto.ProductId, dto.ProductUomId, dto.UomId, dto.TaxId, dto.AccountId);

            var uomQuantity = existing.UomQuantity;
            var configChanged = existing.ProductId != dto.ProductId ||
                                existing.ProductUomId != dto.ProductUomId ||
                                existing.UomId != dto.UomId;

            if (configChanged)
            {
                var productUom = await _uomRepository.GetProductUomAsync(dto.ProductUomId);
                if (productUom == null || !productUom.IsActive)
                    throw new InvalidOperationException("The selected product UOM is missing or inactive.");
                uomQuantity = RoundQuantity(productUom.ConversionFactor, 6);
            }

            var taxRate = dto.TaxId.HasValue
                ? (await _taxRepository.GetByIdAsync(dto.TaxId.Value))!.TaxRate
                : 0m;

            existing.DocId = dto.DocId;
            existing.DocType = NormalizeOptionalText(dto.DocType, 50);
            existing.DocumentType = dto.DocumentType;
            existing.RefType = NormalizeOptionalText(dto.RefType, 50);
            existing.RefId = dto.RefId;
            existing.ProductId = dto.ProductId;
            existing.ProductUomId = dto.ProductUomId;
            existing.UomId = dto.UomId;
            existing.TaxId = dto.TaxId;
            existing.AccountId = dto.AccountId;
            existing.UomQuantity = uomQuantity;
            existing.Quantity = RoundQuantity(dto.Quantity, 4);
            existing.Amount = RoundMoney(dto.Amount);
            existing.DiscountRate = RoundQuantity(dto.DiscountRate, 4);
            existing.TaxRate = RoundQuantity(taxRate, 4);
            existing.Description = dto.Description?.Trim();
            existing.Remarks = dto.Remarks?.Trim();
            existing.UpdatedAt = DateTime.UtcNow;
            ApplyCalculations(existing);
            await _repository.UpdateAsync(existing);
        }

        public Task SoftDeleteAsync(int id) => _repository.SoftDeleteAsync(id);

        private async Task ValidateReferencesAsync(int productId, int productUomId, int uomId, int? taxId, int? accountId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null || product.isDeleted == true)
                throw new InvalidOperationException("The selected product does not exist.");
            if (product.Status != PrimeLedger.Shared.Enums.StatusEnum.ACTIVE)
                throw new InvalidOperationException("The selected product is inactive.");

            var uom = await _uomRepository.GetByIdAsync(uomId);
            if (uom == null) throw new InvalidOperationException("The selected UOM does not exist.");
            if (!uom.IsActive) throw new InvalidOperationException("The selected UOM is inactive.");

            var productUom = await _uomRepository.GetProductUomAsync(productUomId);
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

        private static void Validate(int docId, string? docType, string? refType, int? refId, decimal quantity, decimal amount, decimal discountRate, string? description, string? remarks)
        {
            if (docId <= 0) throw new InvalidOperationException("DocId must be greater than zero.");
            if (quantity <= 0) throw new InvalidOperationException("Quantity must be greater than zero.");
            if (amount < 0) throw new InvalidOperationException("Amount cannot be negative.");
            if (discountRate < 0 || discountRate > 100) throw new InvalidOperationException("DiscountRate must be between 0 and 100.");
            if (description?.Length > 500) throw new InvalidOperationException("Description cannot exceed 500 characters.");
            if (remarks?.Length > 1000) throw new InvalidOperationException("Remarks cannot exceed 1000 characters.");
            if (docType?.Length > 50) throw new InvalidOperationException("DocType cannot exceed 50 characters.");
            if (refType?.Length > 50) throw new InvalidOperationException("RefType cannot exceed 50 characters.");
            if (refId.HasValue && refId.Value <= 0) throw new InvalidOperationException("RefId must be greater than zero.");
        }

        private static void ApplyCalculations(BillDetail detail)
        {
            var gross = detail.Quantity * detail.Amount;
            detail.DiscountAmount = RoundMoney(gross * detail.DiscountRate / 100m);
            detail.Subtotal = RoundMoney(gross - detail.DiscountAmount);
            detail.TaxAmount = RoundMoney(detail.Subtotal * detail.TaxRate / 100m);
            detail.SubtotalInclTax = RoundMoney(detail.Subtotal + detail.TaxAmount);
            detail.BaseQuantity = RoundQuantity(detail.Quantity * detail.UomQuantity, 4);
        }

        private static decimal RoundMoney(decimal value) =>
            decimal.Round(value, 2, MidpointRounding.AwayFromZero);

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

        private static BillDetailDto? ToDto(BillDetail? detail) => detail == null ? null : new BillDetailDto
        {
            Id = detail.Id,
            DocId = detail.DocId,
            DocType = detail.DocType,
            DocumentType = detail.DocumentType,
            RefType = detail.RefType,
            RefId = detail.RefId,
            ProductId = detail.ProductId,
            ProductUomId = detail.ProductUomId,
            UomId = detail.UomId,
            TaxId = detail.TaxId,
            AccountId = detail.AccountId,
            UomQuantity = detail.UomQuantity,
            Quantity = detail.Quantity,
            BaseQuantity = detail.BaseQuantity,
            Amount = detail.Amount,
            DiscountRate = detail.DiscountRate,
            DiscountAmount = detail.DiscountAmount,
            Subtotal = detail.Subtotal,
            TaxRate = detail.TaxRate,
            TaxAmount = detail.TaxAmount,
            SubtotalInclTax = detail.SubtotalInclTax,
            Description = detail.Description,
            Remarks = detail.Remarks,
            CreatedAt = detail.CreatedAt,
            UpdatedAt = detail.UpdatedAt
        };
    }
}
