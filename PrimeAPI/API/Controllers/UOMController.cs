using Microsoft.AspNetCore.Mvc;
using PrimeAPI.Application.Service;
using PrimeAPI.Application.Interface;
using PrimeLedger.Shared.DTO.Products;
using PrimeLedger.Shared.Enums;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Domain;

public class UOMController : ControllerBase
{
    private readonly IProductMetadataService _service;

    public UOMController(IProductMetadataService service)
    {
        _service = service;
    }

    // GET: PrimeAPI/UOM
    [HttpGet]
    public async Task<IActionResult> GetUOMs()
    {
        try
        {
            var uoms = await _service.GetByType(Codetype.UOM);
            return Ok(ApiResponse<List<ProductMetadata>>.SuccessResponse(uoms));
        }
        catch (Exception ex)
        {
            ApiResponse<string> response = ApiResponse<string>.FailureResponse($"An error occurred while retrieving the UOMs: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }
    }

    public async Task<IActionResult> GetUOM(int id)
    {
        try
        {
            var uom = await _service.GetById(id, Codetype.UOM);
            if (uom == null)
            {
                return NotFound(new ApiResponse<string> { Success = false, Message = $"UOM with ID {id} not found." });
            }

            ApiResponse<ProductMetadata> response = ApiResponse<ProductMetadata>.SuccessResponse(uom);
            return Ok(response);
        }
        catch (Exception ex)
        {
            ApiResponse<string> response = ApiResponse<string>.FailureResponse($"An error occurred while retrieving the UOM: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }
    }

    public async Task<IActionResult> CreateUOM([FromBody] CreateProductMetadataDTO uomDTO)
    {
        try
        {
            if (uomDTO.Type != Codetype.UOM)
            {
                return BadRequest(new ApiResponse<string> { Success = false, Message = "Invalid type for UOM creation." });
            }

            var createdUOM = await _service.CreateAsync(uomDTO, Codetype.UOM);
            ApiResponse<ProductMetadataDTO> response = ApiResponse<ProductMetadataDTO>.SuccessResponse(createdUOM);
            return CreatedAtAction(nameof(GetUOM), new { id = createdUOM.Id }, response);
        }
        catch (Exception ex)
        {
            ApiResponse<string> response = ApiResponse<string>.FailureResponse($"An error occurred while creating the UOM: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }
    }

    public async Task<IActionResult> UpdateUOM(int id, [FromBody] UpdateProductMetadataDTO uomDTO)
    {
        try
        {
           
            var updatedUOM = await _service.UpdateAsync(id, uomDTO);
            if (updatedUOM == null)
            {
                return NotFound(new ApiResponse<string> { Success = false, Message = $"UOM with ID {id} not found." });
            }

            return Ok(ApiResponse<UpdateProductMetadataDTO>.SuccessResponse(updatedUOM));
        }
        catch (Exception ex)
        {
            ApiResponse<string> response = ApiResponse<string>.FailureResponse($"An error occurred while updating the UOM: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }
    }

    public async Task<IActionResult> DeleteUOM(int id)
    {
        try
        {
            await _service.DeleteAsync(id);

            return NoContent();
        }
        catch (Exception ex)
        {
            ApiResponse<string> response = ApiResponse<string>.FailureResponse($"An error occurred while deleting the UOM: {ex.Message}");
      
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }
    }
}