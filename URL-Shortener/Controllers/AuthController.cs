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
    public class AuthController(AuthService userService, TurnstileService turnstileService, IOptions<AuthSettings> authSettings) : ControllerBase
    {
        private readonly AuthService _userService = userService;
        private readonly TurnstileService _turnstile = turnstileService;

        private readonly bool _disableRegistration = authSettings.Value.DisableRegistration;
        private readonly TimeSpan _tokenExpires = authSettings.Value.Expires;

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync(RegisterUserDTO dto)
        {
            if (_disableRegistration && !User.IsInRole(UserRoles.Admin))
                return Forbid();

            if (!await VerifyAsync(dto.CaptchaToken))
                return BadRequest(new { error = "Invalid Turnstile token." });

            try
            {
                var jwt = await _userService.RegisterAsync(dto.Name, dto.Email, dto.Password);
                SetJwtCookie(jwt);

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
            if (!await VerifyAsync(dto.CaptchaToken))
                return BadRequest(new { error = "Invalid Turnstile token." });

            try
            {
                var jwt = await _userService.LoginAsync(dto.Email, dto.Password);
                SetJwtCookie(jwt);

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

        private async Task<bool> VerifyAsync(string token, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _turnstile.VerifyTokenAsync(token, cancellationToken);
            }
            catch
            {
                return false;
            }
        }

        private void SetJwtCookie(string jwt)
        {
            Response.Cookies.Append("access_token", jwt, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.Add(_tokenExpires)
            });
        }
    }
}
