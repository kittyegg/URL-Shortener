using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using URL_Shortener.DTO;
using URL_Shortener.Enums;
using URL_Shortener.Models;

namespace URL_Shortener.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(AppDbContext db) : ControllerBase
    {
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAsync(long id, CancellationToken cancellationToken = default)
        {
            if (!User.IsInRole(UserRoles.Admin) && User.FindFirst(ClaimTypes.NameIdentifier)?.Value != id.ToString())
                return Forbid();

            var user = await db.Users.FindAsync([id], cancellationToken);
            if (user == null)
                return NotFound();

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email,
                user.RegisterDate,
                user.LastLoginDate
            });
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteUserAsync(long id, CancellationToken cancellationToken = default)
        {
            if (!User.IsInRole(UserRoles.Admin) && User.FindFirst(ClaimTypes.NameIdentifier)?.Value != id.ToString())
                return Forbid();

            await db.Users.Where(u => u.Id == id).ExecuteDeleteAsync(cancellationToken);
            await db.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        [HttpPatch("{id:long}")]
        public async Task<IActionResult> UpdateUserAsync(long id, UpdateUserDTO dto, CancellationToken cancellationToken = default)
        {
            if (!User.IsInRole(UserRoles.Admin) && User.FindFirst(ClaimTypes.NameIdentifier)?.Value != id.ToString())
                return Forbid();

            var user = await db.Users.FindAsync([id], cancellationToken);
            if (user == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Name))
                user.Name = dto.Name;

            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.Email = dto.Email;

            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.HashedPassword = new PasswordHasher<User>().HashPassword(user, dto.Password);


            await db.SaveChangesAsync(cancellationToken);

            return Ok(new
            {
                user.Id,
                user.Name,
                user.Email,
                user.RegisterDate,
                user.LastLoginDate
            });
        }
    }
}
