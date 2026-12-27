using PrimeAPI.Application.Helpers;
using PrimeAPI.Domain;
using PrimeLedger.Shared.DTO.Products;
using PrimeLedger.Shared.Enums;
using PrimeAPI.Application.DTOs.ProductMetadata;

namespace PrimeAPI.Application.Interface
{
    public interface IProductMetadataService
    {
        Task<List<ProductMetadata>> GetByType(Codetype type);
        Task<List<ProductMetadata>> GetSubByParentCode(Codetype type, int parentId);

        Task<ProductMetadata?> GetById(int id, Codetype type);

        Task<ProductMetadataDTO> CreateAsync(CreateProductMetadataDTO entity, Codetype type);

        Task<UpdateProductMetadataDTO> UpdateAsync(int id, UpdateProductMetadataDTO dto);

        Task DeleteAsync(int id);

        Task<List<MetadataLookUpDto>> GetProductMetadataAutoComplete(string searchTerm, Codetype type, int pageNumber, int pageSize);
    }
}
