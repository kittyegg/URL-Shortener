using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using URL_Shortener.Models;
using URL_Shortener.Responses;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClicksController(AppDbContext db) : ControllerBase
    {
        private readonly AppDbContext _db = db;

        [HttpGet("{id:long}", Name = nameof(GetClickInfoByIdAsync))]
        public async Task<ActionResult<ClickInfo>> GetClickInfoByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var clickInfo = await _db.ClickInfos.FindAsync([id], cancellationToken);
            if (clickInfo == null)
                return NotFound();

            return Ok(clickInfo);
        }

        [HttpGet("byShortUrl/{shortUrlId:long}")]
        public async Task<ActionResult<UrlClicksResponse>> GetByShortUrlIdAsync(
            [FromRoute] long shortUrlId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default
        )
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var clickInfos = await _db.ClickInfos
                .AsNoTracking()
                .Where(c => c.ShortUrlId == shortUrlId)
                .OrderByDescending(c => c.ClickDateTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return Ok(new UrlClicksResponse
            {
                Clicks = clickInfos,
                Page = page,
                Count = clickInfos.Count
            });
        }

        [Authorize]
        [HttpDelete("byShortUrl/{shortUrlId:long}")]
        public async Task<ActionResult> DeleteByShortUrlIdAsync(
            [FromRoute] long shortUrlId,
            CancellationToken cancellationToken = default
        )
        {
            var shortUrl = await _db.ShortUrls.FindAsync([shortUrlId], cancellationToken);
            if (shortUrl == null)
                return NotFound();
            if (!User.IsAdminOrOwner(shortUrl.UserId))
                return Forbid();

            await _db.ClickInfos
                .Where(c => c.ShortUrlId == shortUrlId)
                .ExecuteDeleteAsync(cancellationToken);

            await _db.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}
