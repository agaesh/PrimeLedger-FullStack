using Microsoft.AspNetCore.Mvc;
using PrimeAPI.Application.Interface;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.DTOs.BillDetails;

namespace PrimeAPI.Controllers
{
    [ApiController]
    [Route("PrimeApi/bill-details")]
    public class BillDetailController : ControllerBase
    {
        private readonly IBillDetailService _service;

        public BillDetailController(IBillDetailService service) => _service = service;

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BillDetailDto>> GetById(int id)
        {
            var detail = await _service.GetByIdAsync(id);
            return detail == null ? NotFound() : Ok(detail);
        }

        [HttpGet("document/{docId:int}")]
        public async Task<ActionResult<ApiResponse<PagedResult<BillDetailDto>>>> GetByDocId(
            int docId,
            int pageNumber = 1,
            int pageSize = 10)
        {
            try
            {
                var result = await _service.GetByDocIdAsync(docId, pageNumber, pageSize);
                var pagedResult = new PagedResult<BillDetailDto>
                {
                    Items = result.Items,
                    TotalRecords = result.TotalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)pageSize)
                };
                return Ok(ApiResponse<PagedResult<BillDetailDto>>.SuccessResponse(
                    pagedResult,
                    "Bill details retrieved successfully."));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(ApiResponse<PagedResult<BillDetailDto>>.FailureResponse(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<BillDetailDto>> Create(CreateBillDetailDto dto)
        {
            try
            {
                var id = await _service.AddAsync(dto);
                var created = await _service.GetByIdAsync(id);
                return CreatedAtAction(nameof(GetById), new { id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateBillDetailDto dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch.");
            try
            {
                await _service.UpdateAsync(dto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var detail = await _service.GetByIdAsync(id);
            if (detail == null) return NotFound();
            await _service.SoftDeleteAsync(id);
            return NoContent();
        }
    }
}
