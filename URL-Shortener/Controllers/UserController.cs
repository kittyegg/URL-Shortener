using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using URL_Shortener.Enums;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController(AppDbContext db) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> GetAsync(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default
        )
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var users = await db.Users
                .AsNoTracking()
                .OrderByDescending(u => u.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    u.Email,
                    u.RegisterDate,
                    u.LastLoginDate
                })
                .ToListAsync(cancellationToken);

            return Ok(new { page, count = users.Count, users });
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
    }
}
