using PrimeAPI.Application.Interface;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.Models;
using PrimeAPI.Domain;
using PrimeLedger.Shared.DTO.Products;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly IProductMetadataRepository _metadataRepository;

        public ProductService(IProductRepository repository, IProductMetadataRepository metadataRepository)
        {
            _repository = repository;
            _metadataRepository = metadataRepository;
        }

        public async Task<PagedResult<ProductResponse>> GetProductsAsync(
            int pageNumber,
            int pageSize,
            ProductFilters filters,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(filters);

            if (pageNumber < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than zero.");
            }

            if (pageSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than zero.");
            }

            var items = await _repository.GetProductsAsync(pageNumber, pageSize, filters, cancellationToken);
            var totalRecords = await _repository.GetProductsCountAsync(filters, cancellationToken);

            return new PagedResult<ProductResponse>
            {
                Items = items.Select(ToResponse).ToList(),
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };
        }

        public async Task<ProductResponse> CreateProductAsync(
            CreateProductDto createProductDto,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(createProductDto);

            var product = new Product
            {
                ProductCode = createProductDto.ProductCode,
                Description = createProductDto.Description,
                GroupCode = createProductDto.GroupCode,
                BrandCode = createProductDto.BrandCode,
                SubGroupCode = createProductDto.SubGroupCode,
                CategoryCode = createProductDto.CategoryCode,
                UOM = createProductDto.UOM,
                IsInventory = createProductDto.IsInventory,
                IsService = createProductDto.IsService,
                IsAssembly = createProductDto.IsAssembly,
                IsPackage = createProductDto.IsPackage,
                IsDeposit = createProductDto.IsDeposit,
                IsTaxable = createProductDto.IsTaxable,
                TaxCode = createProductDto.TaxCode,
                SellingPrice = createProductDto.SellingPrice,
                CostPrice = createProductDto.CostPrice
            };

            var createdProduct = await _repository.AddAsync(product, cancellationToken);
            return ToResponse(createdProduct);
        }

        public async Task<ProductResponse?> GetProductByIdAsync(int id, CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(id, cancellationToken);
            return product is null ? null : ToResponse(product);
        }

        public async Task<ProductResponse?> UpdateProductAsync(
            int id,
            UpdateProductDto updateProductDto,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(updateProductDto);

            var product = await _repository.GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                return null;
            }

            product.ProductCode = updateProductDto.ProductCode;
            product.Description = updateProductDto.Description;
            product.GroupCode = updateProductDto.GroupCode;
            product.BrandCode = updateProductDto.BrandCode;
            product.SubGroupCode = updateProductDto.SubGroupCode;
            product.CategoryCode = updateProductDto.CategoryCode;
            product.UOM = updateProductDto.UOM;
            product.IsInventory = updateProductDto.IsInventory;
            product.IsService = updateProductDto.IsService;
            product.IsAssembly = updateProductDto.IsAssembly;
            product.IsPackage = updateProductDto.IsPackage;
            product.IsDeposit = updateProductDto.IsDeposit;
            product.IsTaxable = updateProductDto.IsTaxable;
            product.TaxCode = updateProductDto.TaxCode;
            product.SellingPrice = updateProductDto.SellingPrice;
            product.CostPrice = updateProductDto.CostPrice;
            product.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(product, cancellationToken);
            return ToResponse(product);
        }

        public Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken)
        {
            return _repository.DeleteAsync(id, cancellationToken);
        }

        public async Task<bool> UpdateProductGlAccountsAsync(
            int id,
            UpdateProductGlAccountsDto updateGlAccountsDto,
            CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(updateGlAccountsDto);

            var product = await _repository.GetByIdAsync(id, cancellationToken);
            if (product is null)
            {
                return false;
            }

            product.SalesGLId = updateGlAccountsDto.SalesGLId;
            product.PurchaseGLId = updateGlAccountsDto.PurchaseGLId;
            product.inventoryGLId = updateGlAccountsDto.InventoryGLId;
            product.COGSGLId = updateGlAccountsDto.COGSGLId;
            product.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(product, cancellationToken);
            return true;
        }

        public async Task<PagedResult<UomResponse>> GetProductUomsAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            if (pageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than zero.");
            if (pageSize < 1)
                throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than zero.");
            if ((long)(pageNumber - 1) * pageSize > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "The requested page is too large.");

            var (uoms, totalRecords) = await _metadataRepository.GetByCodeTypePagedAsync(
                Codetype.UOM,
                pageNumber,
                pageSize);
            var items = uoms
                .Select(uom => new UomResponse(
                    uom.Id,
                    uom.Code,
                    uom.Description,
                    uom.Status == StatusEnum.ACTIVE && uom.isDeleted != true,
                    ToUtcOffset(uom.CreatedAt),
                    uom.UpdatedAt is { } updatedAt ? ToUtcOffset(updatedAt) : null))
                .ToList();

            return new PagedResult<UomResponse>
            {
                Items = items,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };
        }

        private static ProductResponse ToResponse(Product product)
        {
            return new ProductResponse(
                product.Id,
                product.ProductCode,
                product.Description,
                product.GroupCode,
                product.BrandCode,
                product.SubGroupCode,
                product.CategoryCode,
                product.UOM,
                product.IsInventory,
                product.IsService,
                product.IsAssembly,
                product.IsPackage,
                product.IsDeposit,
                product.IsTaxable,
                product.TaxCode,
                product.SellingPrice,
                product.CostPrice,
                product.SalesGLId,
                product.PurchaseGLId,
                product.inventoryGLId,
                product.COGSGLId,
                product.IsActive,
                ToUtcOffset(product.CreatedAt),
                product.UpdatedAt is { } updatedAt ? ToUtcOffset(updatedAt) : null);
        }

        private static DateTimeOffset ToUtcOffset(DateTime value) =>
            new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
    }
}
