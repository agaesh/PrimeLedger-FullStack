using Microsoft.AspNetCore.Mvc;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.Interface;
using PrimeAPI.Application.DTOs.BillHeaders;

namespace PrimeAPI.Controllers
{
    [ApiController]
    [Route("PrimeApi/po-headers")]
    public sealed class POHeaderController : ControllerBase
    {
        private readonly IPOHeaderService _service;

        public POHeaderController(IPOHeaderService service) => _service = service;

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<POHeaderResponseDto>>> GetById(int id)
        {
            var header = await _service.GetByIdAsync(id);
            return header == null
                ? NotFound(ApiResponse<POHeaderResponseDto>.FailureResponse($"PO header {id} was not found."))
                : Ok(ApiResponse<POHeaderResponseDto>.SuccessResponse(header, "PO header retrieved successfully."));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<POHeaderResponseDto>>> Create(CreatePOHeaderDto dto)
        {
            try
            {
                var id = await _service.AddAsync(dto);
                var created = await _service.GetByIdAsync(id);
                return CreatedAtAction(
                    nameof(GetById),
                    new { id },
                    ApiResponse<POHeaderResponseDto>.SuccessResponse(created!, "PO header created successfully."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<POHeaderResponseDto>.FailureResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<POHeaderResponseDto>.FailureResponse(ex.Message));
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdatePOHeaderDto dto)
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
