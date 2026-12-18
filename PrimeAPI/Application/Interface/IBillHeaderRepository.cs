using PrimeAPI.Domain;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Application.Interface
{
    public interface IBillHeaderRepository
    {
        Task<BillHeader?> GetByIdAsync(int id);
        Task<bool> DocumentNumberExistsAsync(string documentNumber, int? exceptId = null);
        Task<IReadOnlyList<BillHeader>> GetAllAsync(int pageNumber, int pageSize, DocumentType? documentType);
        Task<int> GetTotalRecordsAsync(DocumentType? documentType);
        Task<BillHeader> AddAsync(BillHeader header);
        Task UpdateAsync(BillHeader header);
    }
}
