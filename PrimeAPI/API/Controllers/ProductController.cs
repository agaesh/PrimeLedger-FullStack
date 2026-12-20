using Microsoft.AspNetCore.Mvc;
using PrimeAPI.Application.Helpers;
using PrimeAPI.Application.Interface;
using PrimeAPI.Application.Models;
using PrimeLedger.Shared.DTO.Products;

namespace PrimeAPI.API.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ProductResponse>>> GetProducts(
            int pageNumber = 1,
            int pageSize = 10,
            [FromQuery(Name = "product_code")] string? productCode = null,
            [FromQuery(Name = "description")] string? description = null,
            [FromQuery(Name = "group_code")] string? groupCode = null,
            [FromQuery(Name = "brand_code")] string? brandCode = null,
            [FromQuery(Name = "sub_group_code")] string? subGroupCode = null,
            [FromQuery(Name = "is_inventory")] bool? isInventory = null,
            [FromQuery(Name = "is_package")] bool? isPackage = null,
            [FromQuery(Name = "is_assembly")] bool? isAssembly = null,
            [FromQuery(Name = "is_service")] bool? isService = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var filters = new ProductFilters
                {
                    ProductCode = productCode,
                    Description = description,
                    GroupCode = groupCode,
                    BrandCode = brandCode,
                    SubGroupCode = subGroupCode,
                    IsInventory = isInventory,
                    IsPackage = isPackage,
                    IsAssembly = isAssembly,
                    IsService = isService
                };
                var pagedProducts = await _productService.GetProductsAsync(
                    pageNumber,
                    pageSize,
                    filters,
                    cancellationToken);
                return Ok(pagedProducts);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("uoms")]
        public async Task<ActionResult<List<UomResponse>>> GetProductUoms(CancellationToken cancellationToken)
        {
            var uoms = await _productService.GetProductUomsAsync(cancellationToken);
            return Ok(uoms);
        }

        [HttpPost]
        public async Task<ActionResult<ProductResponse>> CreateProduct(
            [FromBody] CreateProductDto createProductDto,
            CancellationToken cancellationToken)
        {
            var product = await _productService.CreateProductAsync(createProductDto, cancellationToken);

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponse>> GetProductById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var product = await _productService.GetProductByIdAsync(id, cancellationToken);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ProductResponse>> UpdateProduct(
            Guid id,
            [FromBody] UpdateProductDto updateProductDto,
            CancellationToken cancellationToken)
        {
            var product = await _productService.UpdateProductAsync(id, updateProductDto, cancellationToken);
            return product is null ? NotFound() : Ok(product);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid id, CancellationToken cancellationToken)
        {
            var deleted = await _productService.DeleteProductAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }

        [HttpPut("{id:guid}/gl-accounts")]
        public async Task<IActionResult> UpdateProductGlAccounts(
            Guid id,
            [FromBody] UpdateProductGlAccountsDto updateGlAccountsDto,
            CancellationToken cancellationToken)
        {
            var updated = await _productService.UpdateProductGlAccountsAsync(
                id,
                updateGlAccountsDto,
                cancellationToken);
            return updated ? NoContent() : NotFound();
        }
    }
}