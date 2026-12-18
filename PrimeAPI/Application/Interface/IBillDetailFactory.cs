using PrimeAPI.Domain;
using PrimeLedger.Shared.DTO.BillHeaders;

namespace PrimeAPI.Application.Interface
{
    public interface IBillDetailFactory
    {
        Task<BillDetail> BuildForHeaderAsync(CreateBillHeaderDetailDto dto, BillHeader header);
    }
}
