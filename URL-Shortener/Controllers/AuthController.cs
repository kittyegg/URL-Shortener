using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using URL_Shortener.DTO;
using URL_Shortener.Enums;
using URL_Shortener.Services;
using URL_Shortener.Settings;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(UserService userService, IOptions<AuthSettings> authSettings) : ControllerBase
    {
        private readonly UserService _userService = userService;

        private readonly bool _disableRegistration = authSettings.Value.DisableRegistration;

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync(RegisterUserDTO dto)
        {
            if (_disableRegistration && !User.IsInRole(UserRoles.Admin))
                return Forbid("Registration is disabled.");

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
