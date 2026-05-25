using Book_System.Models.DTOs;
using Book_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Book_System.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;

        public AuthController(IAuthService service)
        {
            _service = service;
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto)
        {
            var result =
                await _service.LoginAsync(dto);

            if (result == null)
            {
                return Unauthorized(
                    new ApiResponseDto<object>
                    {
                        Success = false,
                        Message = "Invalid email or password",
                        Data = null
                    });
            }

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = "Login successful",
                Data = result
            });
        }

        // REGISTER ADMIN
        [HttpPost("register-admin")]
        public async Task<IActionResult> RegisterAdmin(
            [FromBody] AdminRegisterDto dto)
        {
            var result =
                await _service.RegisterAdminAsync(dto);

            return Ok(new ApiResponseDto<object>
            {
                Success = true,
                Message = result,
                Data = null
            });
        }
    }
}