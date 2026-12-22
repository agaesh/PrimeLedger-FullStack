using Microsoft.AspNetCore.Mvc;
using PrimeAPI.Application.Interface;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.DTOs.Creditor;

namespace PrimeAPI.Controllers
{
    [ApiController]
    [Route("PrimeApi/creditors")]
    public class CreditorController : ControllerBase
    {
        private readonly ICreditorService _service;
        public CreditorController(ICreditorService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<PagedResult<CreditorDTO>>> GetAll(int pageNumber = 1, int pageSize = 10, string? search = null)
        {
            try
            {
                var result = await _service.GetAllAsync(pageNumber, pageSize, search);
                return Ok(new PagedResult<CreditorDTO>
                {
                    Items = result.Items,
                    TotalRecords = result.TotalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling(result.TotalRecords / (double)pageSize)
                });
            }
            catch (ArgumentOutOfRangeException ex) { return BadRequest(ex.Message); }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CreditorDTO>> GetById(int id)
        {
            var creditor = await _service.GetByIdAsync(id);
            return creditor == null ? NotFound() : Ok(creditor);
        }

        [HttpGet("by-code/{creditorCode}")]
        public async Task<ActionResult<CreditorDTO>> GetByCreditorCode(string creditorCode)
        {
            var creditor = await _service.GetByCreditorCodeAsync(creditorCode);
            return creditor == null ? NotFound() : Ok(creditor);
        }

        [HttpPost]
        public async Task<ActionResult<CreditorDTO>> Create(CreditorCreateDTO dto)
        {
            try
            {
                var id = await _service.AddAsync(dto);
                var created = await _service.GetByIdAsync(id);
                return CreatedAtAction(nameof(GetById), new { id }, created);
            }
            catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CreditorUpdateDTO dto)
        {
            if (id != dto.Id) return BadRequest("ID mismatch.");
            try
            {
                await _service.UpdateAsync(dto);
                return NoContent();
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var creditor = await _service.GetByIdAsync(id);
            if (creditor == null) return NotFound();
            await _service.SoftDeleteAsync(id);
            return NoContent();
        }
    }
}
