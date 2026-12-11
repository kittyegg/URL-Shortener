using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using URL_Shortener.Enums;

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

        // todo: add update user endpoint
    }
}
