using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Information_And_Purchasing.Application.DTO.ProductDTO;
using Order_Information_And_Purchasing.Application.Services;
using Order_Information_And_Purchasing.Common;

namespace Order_Information_And_Purchasing.Presentation.Controllers.ProductController
{
    [Authorize]
    [ApiController]
    [Route("api/products")]
    [AllowAnonymous]
    public class ProductControllers : ControllerBase
    {
        protected readonly IService _service;
        public ProductControllers(IService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateProductAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _service.GetAllProductsAsync();

            if (!products.IsSuccess)
                return NotFound(products);

            return Ok(products);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest(ServiceResponse<ResponseProductDTO>.Fail("Product not found."));

            var product = await _service.GetProductByIdAsync(id);
            if (!product.IsSuccess)
                return NotFound("Product not found.");

            return Ok(product);
        }
        [HttpGet("page")]
        public async Task<IActionResult> GetPageProducts([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {

            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(ServiceResponse<List<ResponseProductDTO>>.Fail("The page number or size cannot be less than 1."));

            var result = await _service.GetPagedProductsAsync(pageNumber, pageSize);

            if (!result.IsSuccess)
                return NotFound("Products not found.");

            return Ok(result);
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateProduct([FromRoute] Guid id, [FromBody] UpdateProductDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.UpdateProductAsync(id, dto);

            if (!result.IsSuccess)
                return NotFound("Product not found.");

            return Ok(result);
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var result = await _service.DeleteProductAsync(id);

            if (!result.IsSuccess)
                return NotFound("Product not found.");

            return Ok(result);
        }
    }
}
