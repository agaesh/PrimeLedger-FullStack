using PrimeAPI.Domain;

namespace PrimeAPI.Application.Interface
{
    public interface IPOHeaderRepository
    {
        Task<POHeader?> GetByIdAsync(int id);
        Task<POHeader?> GetByBillHeaderIdAsync(int billHeaderId);
        Task<POHeader> AddAsync(POHeader header);
        Task UpdateAsync(POHeader header);
    }
}
