using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using URL_Shortener.Enums;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = UserRoles.Admin)]
    public class AdminController(AppDbContext db) : ControllerBase
    {
        [HttpGet("users")]
        public async Task<IActionResult> GetUsersAsync(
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
    }
}
