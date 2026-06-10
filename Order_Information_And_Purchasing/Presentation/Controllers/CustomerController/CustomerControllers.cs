using AutoMapper;
using Azure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Information_And_Purchasing.Application.DTO.CustomerDTO;
using Order_Information_And_Purchasing.Application.Services;
using Order_Information_And_Purchasing.Common;
using Order_Information_And_Purchasing.Infrastructure.UnitOfWork;
using Order_Information_And_Purchasing.Model;

namespace Order_Information_And_Purchasing.Presentation.Controllers.CustomerController
{
    [Authorize]
    [ApiController]
    [Route("api/customers")]
    [AllowAnonymous]
    public class CustomerControllers : ControllerBase
    {
        private readonly IService _service;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public CustomerControllers(IService service,IMapper mapper,IUnitOfWork unitOfWork)
        {
            _service = service;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateCustomerAsync(dto);

            if (result.IsSuccess)
                return Ok(result);

            return BadRequest(result);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _service.GetAllCustomersAsync();

            if (!customers.IsSuccess)
                return NotFound(customers);

            return Ok(customers);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCustomerById(Guid id)
        {
            var customer = await _service.GetCustomerByIdAsync(id);

            if (!customer.IsSuccess)
                return NotFound(customer);

            return Ok(customer);
        }
        [HttpGet("page")]
        public async Task<IActionResult> GetPageCustomers([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(ServiceResponse<List<ResponseCustomerDTO>>.Fail("The page number or size cannot be less than 1."));

            var result = await _service.GetPagedCustomersAsync(pageNumber, pageSize);

            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(result);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer([FromRoute]Guid id,[FromBody] UpdateCustomerDTO dto)
        {

            var result = await _service.UpdateCustomerAsync(id,dto);
            if (!result.IsSuccess)
                return NotFound(result);

            return Ok(new { isSuccess = true, message = "Müşteri başarıyla güncellendi." });
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCustomer(Guid id)
        {
            var customer = await _service.DeleteCustomerAsync(id);

            if (!customer.IsSuccess)
                return NotFound(customer);

            return Ok(customer);
        }
    }
}
