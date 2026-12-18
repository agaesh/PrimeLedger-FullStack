using PrimeAPI.Domain;

namespace PrimeAPI.Application.Interface
{
    public interface IUomRepository
    {
        Task<Uom?> GetByIdAsync(int id);
        Task<ProductUom?> GetProductUomAsync(int productUomId);
    }
}
