using Microsoft.AspNetCore.Mvc;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeLedger.Shared.DTO.Products;
using PrimeLedger.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace PrimeAPI.API.Controllers
{
    [Route("PrimeAPI/[controller]")]
    [ApiController]
    public class UOMController : ControllerBase
    {
        private readonly IProductMetadataService _service;

        public UOMController(IProductMetadataService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductMetadata>>> GetUoms(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, int.MaxValue)] int pageSize = 10)
        {
            var uoms = await _service.GetByType(Codetype.UOM, pageNumber, pageSize);
            return Ok(uoms);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductMetadata>> GetUom(int id)
        {
            var uom = await _service.GetById(id, Codetype.UOM);
            return uom == null ? NotFound() : Ok(uom);
        }

        [HttpPost]
        public async Task<ActionResult<ProductMetadataDTO>> CreateUom(
            [FromBody] CreateProductMetadataDTO request)
        {
            var createdUom = await _service.CreateAsync(request, Codetype.UOM);
            return CreatedAtAction(nameof(GetUom), new { id = createdUom.Id }, createdUom);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUom(
            int id,
            [FromBody] UpdateProductMetadataDTO request)
        {
            var uom = await _service.GetById(id, Codetype.UOM);
            if (uom == null)
                return NotFound();

            await _service.UpdateAsync(id, request);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUom(int id)
        {
            var uom = await _service.GetById(id, Codetype.UOM);
            if (uom == null)
                return NotFound();

            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
