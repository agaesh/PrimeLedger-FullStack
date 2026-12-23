using Microsoft.AspNetCore.Mvc;
using PrimeAPI.Application.Interface;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.DTOs.Debtor;

namespace PrimeAPI.Controllers
{
    [ApiController]
    [Route("PrimeApi/debtors")]
    public class DebtorController : ControllerBase
    {
        private readonly IDebtorService _service;
        public DebtorController(IDebtorService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<PagedResult<DebtorDTO>>> GetAll(int pageNumber = 1, int pageSize = 10, string? search = null)
        {
            try
            {
                var result = await _service.GetAllAsync(pageNumber, pageSize, search);
                return Ok(new PagedResult<DebtorDTO>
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
        public async Task<ActionResult<DebtorDTO>> GetById(int id)
        {
            var debtor = await _service.GetByIdAsync(id);
            return debtor == null ? NotFound() : Ok(debtor);
        }

        [HttpGet("by-code/{debtorCode}")]
        public async Task<ActionResult<DebtorDTO>> GetByDebtorCode(string debtorCode)
        {
            var debtor = await _service.GetByDebtorCodeAsync(debtorCode);
            return debtor == null ? NotFound() : Ok(debtor);
        }

        [HttpPost]
        public async Task<ActionResult<DebtorDTO>> Create(DebtorCreateDTO dto)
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
        public async Task<IActionResult> Update(int id, DebtorUpdateDTO dto)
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
            var debtor = await _service.GetByIdAsync(id);
            if (debtor == null) return NotFound();
            await _service.SoftDeleteAsync(id);
            return NoContent();
        }
    }
}
