using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Order_Information_And_Purchasing.Application.DTO.AuthDTO;
using Order_Information_And_Purchasing.Application.Services;

namespace Order_Information_And_Purchasing.Presentation.Controllers.AuthController
{
    [Authorize]
    [ApiController]
    [Route("api/auth")]
    public class AuthControllers : ControllerBase
    {
        private readonly IService _service;

        public AuthControllers(IService service)
        {
            _service = service;
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDTO login)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.LoginAsync(login);

            if (!result.IsSuccess)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
