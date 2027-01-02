using PrimeAPI.Application.Helpers;
using PrimeLedger.Shared.DTO.Products;
using PrimeLedger.Shared.Enums;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
namespace PrimeAPI.Application.Service
{
    public class ProductMetadataService : IProductMetadataService
    {
 
        private readonly IProductMetadataRepository _repository;

        public ProductMetadataService(IProductMetadataRepository repository)
        {
            _repository= repository;
        }

        public async Task<PagedResult<ProductMetadata>> GetByType(
            Codetype type,
            int pageNumber,
            int pageSize)
        {
            ValidatePagination(pageNumber, pageSize);
            var (items, totalRecords) = await _repository.GetByCodeTypePagedAsync(type, pageNumber, pageSize);
            return CreatePage(items, totalRecords, pageNumber, pageSize);
        }

        public async Task<PagedResult<ProductMetadata>> GetSubByParentCode(
            Codetype type,
            int parentId,
            int pageNumber,
            int pageSize)
        {
            ValidatePagination(pageNumber, pageSize);
            var (items, totalRecords) = await _repository.GetByParentCodePagedAsync(
                type,
                parentId,
                pageNumber,
                pageSize);
            return CreatePage(items, totalRecords, pageNumber, pageSize);
        }
        public async Task<ProductMetadata?> GetById(int id, Codetype type)
        {
            var metadata = await _repository.GetByIdAsync(id);
            return metadata?.type == type ? metadata : null;
        }

        public async Task<ProductMetadataDTO> CreateAsync(CreateProductMetadataDTO entity, Codetype type)
        {
     
            var productMetadata = new ProductMetadata
            {
                Code = entity.Code,
                Description = entity.Description,
                type = type,
                Status = entity.Status,
                ParentId = entity.ParentId,
                CreatedAt = DateTime.UtcNow
            };

            // Save and return the actual entity with Id populated
            var result = await _repository.AddAsync(productMetadata);

            // Map from the saved entity, not the request
            var dto = new ProductMetadataDTO
            {
                Id = result.Id, // now populated
                Code = result.Code,
                Description = result.Description,
                Type = result.type,
                Status = result.Status,
                ParentId = result.ParentId,
                CreatedAt = result.CreatedAt
            };

            return dto;
        }


        public async Task<UpdateProductMetadataDTO> UpdateAsync(int id, UpdateProductMetadataDTO dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Product metadata with ID {id} was not found.");

            existing.Description = dto.Description;
            existing.Status = dto.Status;
            existing.UpdatedAt = dto.UpdatedAt;
            await _repository.UpdateAsync(existing);

            // Return the DTO directly
            return dto;
        }

        public async Task DeleteAsync(int id)
        {
            if(id <= 0) throw new ArgumentException("Id must be greater than zero.", nameof(id));

            if (await _repository.ExistChildren(id))
            {
                throw new InvalidOperationException($"Cannot Delete Entity with ID: {id} as the child exists");
            }

            await _repository.DeleteAsync(id);
        }

        private static void ValidatePagination(int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be greater than zero.");
            if (pageSize < 1)
                throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be greater than zero.");
            if ((long)(pageNumber - 1) * pageSize > int.MaxValue)
                throw new ArgumentOutOfRangeException(nameof(pageNumber), "The requested page is too large.");
        }

        private static PagedResult<ProductMetadata> CreatePage(
            IReadOnlyList<ProductMetadata> items,
            int totalRecords,
            int pageNumber,
            int pageSize) =>
            new()
            {
                Items = items,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize)
            };
    }
}
