using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Information_And_Purchasing.Application.DTO.CustomerDTO;
using Order_Information_And_Purchasing.Application.DTO.OrderDetailDTO;
using Order_Information_And_Purchasing.Application.DTO.OrderDTO;
using Order_Information_And_Purchasing.Application.DTO.ProductDTO;
using Order_Information_And_Purchasing.Application.Services;
using Order_Information_And_Purchasing.Common;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Presentation.Controllers.OrderController
{
    [Authorize]
    [ApiController]
    [Route("api/order")]
    [AllowAnonymous]
    public class OrderControllers:ControllerBase
    {
        private readonly IService _service;
        public OrderControllers(IService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateOrderAsync(dto);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var products = await _service.GetOrdersWithDetailAsync();

            if (!products.IsSuccess)
                return NotFound(products);

            return Ok(products);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest(ServiceResponse<ResponseOrderDTO>.Fail("Order not found."));

            var order = await _service.GetOrderByIdAsync(id);
            if (!order.IsSuccess)
                return NotFound("Order not found.");

            return Ok(order);
        }
        [HttpGet("page")]
        public async Task<IActionResult> GetPageOrders([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {

            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(ServiceResponse<List<ResponseOrderDTO>>.Fail("The page number or size cannot be less than 1."));

            var result = await _service.GetPagedOrdersWithDetailAsync(pageNumber, pageSize);

            if (!result.IsSuccess)
                return NotFound("Orders not found.");

            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateOrder([FromBody] UpdateOrderDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.UpdateOrderAsync(dto);

            if (!result.IsSuccess)
                return NotFound("Order not found.");

            return Ok(result);
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteOrder(Guid id)
        {
            var result = await _service.DeleteOrderAsync(id);

            if (!result.IsSuccess)
                return NotFound("Order not found.");

            return Ok(result);
        }
    }
}
