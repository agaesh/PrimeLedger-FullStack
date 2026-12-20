using PrimeAPI.Domain;

namespace PrimeAPI.Application.Interface
{
    public interface IUomRepository
    {
        Task<List<Uom>> GetAllAsync(CancellationToken cancellationToken);
        Task<Uom?> GetByIdAsync(int id);
        Task<ProductUom?> GetProductUomAsync(int productUomId);
    }
}
