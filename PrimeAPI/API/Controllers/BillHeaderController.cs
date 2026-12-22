using Microsoft.AspNetCore.Mvc;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.Interface;
using PrimeAPI.Application.DTOs.BillHeaders;
using PrimeLedger.Shared.Enums;

namespace PrimeAPI.Controllers
{
    [ApiController]
    [Route("PrimeApi/bill-headers")]
    public sealed class BillHeaderController : ControllerBase
    {
        private readonly IBillHeaderService _service;

        public BillHeaderController(IBillHeaderService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<BillHeaderListDto>>>> GetAll(
            int pageNumber = 1,
            int pageSize = 10,
            DocumentType? documentType = null)
        {
            try
            {
                var result = await _service.GetAllAsync(pageNumber, pageSize, documentType);
                var page = new PagedResult<BillHeaderListDto>
                {
                    Items = result.Items,
                    TotalRecords = result.TotalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)pageSize)
                };
                return Ok(ApiResponse<PagedResult<BillHeaderListDto>>.SuccessResponse(page, "Bill headers retrieved successfully."));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(ApiResponse<PagedResult<BillHeaderListDto>>.FailureResponse(ex.Message));
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<BillHeaderResponseDto>>> GetById(int id)
        {
            var header = await _service.GetByIdAsync(id);
            return header == null
                ? NotFound(ApiResponse<BillHeaderResponseDto>.FailureResponse($"Bill header {id} was not found."))
                : Ok(ApiResponse<BillHeaderResponseDto>.SuccessResponse(header, "Bill header retrieved successfully."));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<BillHeaderResponseDto>>> Create(CreateBillHeaderDto dto)
        {
            try
            {
                var id = await _service.AddAsync(dto);
                var created = await _service.GetByIdAsync(id);
                return CreatedAtAction(
                    nameof(GetById),
                    new { id },
                    ApiResponse<BillHeaderResponseDto>.SuccessResponse(created!, "Bill header created successfully."));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<BillHeaderResponseDto>.FailureResponse(ex.Message));
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateBillHeaderDto dto)
        {
            if (id != dto.Id)
                return BadRequest(ApiResponse<string>.FailureResponse("ID mismatch."));
            try
            {
                await _service.UpdateAsync(dto);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<string>.FailureResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<string>.FailureResponse(ex.Message));
            }
        }
    }
}
