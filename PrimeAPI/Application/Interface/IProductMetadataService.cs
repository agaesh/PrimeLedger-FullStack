using PrimeAPI.Application.Helpers;
using PrimeAPI.Domain;
using PrimeLedger.Shared.DTO.Products;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Interface
{
    public interface IProductMetadataService
    {
        Task<PagedResult<ProductMetadata>> GetByType(Codetype type, int pageNumber, int pageSize);
        Task<PagedResult<ProductMetadata>> GetSubByParentCode(
            Codetype type,
            int parentId,
            int pageNumber,
            int pageSize);

        Task<ProductMetadata?> GetById(int id, Codetype type);

        Task<ProductMetadataDTO> CreateAsync(CreateProductMetadataDTO entity, Codetype type);

        Task<UpdateProductMetadataDTO> UpdateAsync(int id, UpdateProductMetadataDTO dto);

        Task DeleteAsync(int id);
    }
}
