using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using URL_Shortener.DTO;
using URL_Shortener.Enums;
using URL_Shortener.Services;
using URL_Shortener.Settings;
using URL_Shortener.Responses;
using URL_Shortener.Exceptions;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(AuthService userService, IOptions<AuthSettings> authSettings) : ControllerBase
    {
        private readonly AuthService _userService = userService;

        private readonly bool _disableRegistration = authSettings.Value.DisableRegistration;

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync(RegisterUserDTO dto)
        {
            if (_disableRegistration && !User.IsInRole(UserRoles.Admin))
                return Forbid();

            try
            {
                var jwt = await _userService.RegisterAsync(dto.Name, dto.Email, dto.Password);
                return Ok(jwt);
            }
            catch (AuthException ex)
            {
                return BadRequest(new AuthErrorResponse(ex.Email, ex.Message));
            }
            catch
            {
                throw;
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
            catch (AuthException ex)
            {
                return BadRequest(new AuthErrorResponse(ex.Email, "Invalid email or password."));
            }
            catch
            {
                throw;
            }
        }
    }
}
