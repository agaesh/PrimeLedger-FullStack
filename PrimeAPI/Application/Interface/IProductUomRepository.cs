using PrimeAPI.Domain;

namespace PrimeAPI.Application.Interface
{
    public interface IProductUomRepository
    {
        Task<ProductUom?> GetByIdAsync(int id);
    }
}
