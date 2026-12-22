using PrimeAPI.Domain;
using PrimeAPI.Application.DTOs.BillHeaders;

namespace PrimeAPI.Application.Interface
{
    public interface IBillDetailFactory
    {
        Task<BillDetail> BuildForHeaderAsync(CreateBillHeaderDetailDto dto, BillHeader header);
    }
}
