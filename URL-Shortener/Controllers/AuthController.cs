using Microsoft.AspNetCore.Mvc;
using URL_Shortener.DTO;
using URL_Shortener.Services;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(UserService userService) : ControllerBase
    {
        private readonly UserService _userService = userService;

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync(RegisterUserDTO dto)
        {
            try
            {
                var jwt = await _userService.RegisterAsync(dto.Name, dto.Email, dto.Password);
                return Ok(jwt);
            }
            catch
            {
                return BadRequest("This user already exists.");
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync(LoginUserDTO dto)
        {
            try
            {
                var jwt = await _userService.LoginAsync(dto.Email, dto.Password);
                return Ok(jwt);
            }
            catch
            {
                return BadRequest("Invalid email or password.");
            }
        }
    }
}
