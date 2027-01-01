
using PrimeAPI.Domain;
using PrimeLedger.Shared.Enums;
using PrimeLedger.Shared.DTO.Products;

namespace PrimeAPI.Application.Interface
{
    public interface IProductMetadataRepository
    {
        Task<ProductMetadata?> GetByIdAsync(int id);
        Task<(IReadOnlyList<ProductMetadata> Items, int TotalRecords)> GetByCodeTypePagedAsync(
            Codetype codeType,
            int pageNumber,
            int pageSize);
        Task<(IReadOnlyList<ProductMetadata> Items, int TotalRecords)> GetByParentCodePagedAsync(
            Codetype codeType,
            int parentId,
            int pageNumber,
            int pageSize);
        Task<ProductMetadata> AddAsync(ProductMetadata entity);

        Task UpdateAsync(ProductMetadata entity);

        Task<bool> DeleteAsync(int id);

        Task<bool> ExistChildren(int id);
    }
}
