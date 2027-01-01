using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.Service;
using PrimeAPI.Application.Interface;
using PrimeAPI.Domain;
using PrimeLedger.Shared.DTO.Products; // Fixed typo 'f' to 't
using PrimeLedger.Shared.Enums;
using System.ComponentModel.DataAnnotations;

namespace PrimeAPI.API.Controllers
{
    [Route("PrimeApi/[Controller]")]
    [ApiController]
    public class BrandController:ControllerBase
    {
        private readonly IProductMetadataService _service;

        public BrandController(IProductMetadataService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductMetadata>>> GetBrands(
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, int.MaxValue)] int pageSize = 10)
        {
            var brands = await _service.GetByType(Codetype.BRAND, pageNumber, pageSize);
            return Ok(brands);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrand(int id)
        {
            var brand = await _service.GetById(id, Codetype.BRAND);
            if (brand == null)
            {
                return NotFound(new { message = $"Product group with ID {id} was not found." });
            }
            return Ok(brand);
        }

        [HttpGet("{BrandId}/categories")]
        public async Task<ActionResult<PagedResult<ProductMetadata>>> GetCategoryByBrand(
            int BrandId,
            [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
            [FromQuery, Range(1, int.MaxValue)] int pageSize = 10)
        {
            var category = await _service.GetSubByParentCode(
                Codetype.CATEGORY,
                BrandId,
                pageNumber,
                pageSize);
            return Ok(category);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBrand(int id, [FromBody] UpdateProductMetadataDTO brandDTO)
        {
            try
            {
                // Service layer handles validation + EF state tracking
                await _service.UpdateAsync(id,brandDTO);
                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Check existence via service layer
                var exists = await _service.GetById(id, Codetype.BRAND) != null;
                if (!exists)
                {
                    return NotFound(new { message = $"Brand with ID {id} no longer exists." });
                }
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                   ApiResponse<string>.FailureResponse(
                       $"An error occurred while updating the product group: {ex.Message}"
                   )
                );
            }
        }

        // POST: PrimeAPI/Brand
        [HttpPost]
        public async Task<IActionResult> PostBrand([FromBody] CreateProductMetadataDTO brand)
        {
            try
            {
                var CreateBrand = await _service.CreateAsync(brand, Codetype.BRAND);
                return StatusCode(
                    StatusCodes.Status201Created,
                    ApiResponse<ProductMetadataDTO>.SuccessResponse(
                        CreateBrand,
                        $"Brand '{brand.Code}' has been created successfully."
                    )
                );
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                 ApiResponse<string>.FailureResponse(
                     $"An error occurred while creating the product group: {ex.Message}"
                 )
              );
            }
        }

        // DELETE: PrimeAPI/Brand/5
        [HttpDelete("{id}")]
       public async Task<IActionResult> DeleteBrand(int id)
        {
            try
            {
                await _service.DeleteAsync(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                ApiResponse<string>.FailureResponse(
                    $"An error occurred while deleting the product group: {ex.Message}"
                ));
            }
        }
    }
}
