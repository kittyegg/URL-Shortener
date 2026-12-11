using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using URL_Shortener.DTO;
using URL_Shortener.Models;
using HashidsNet;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using URL_Shortener.Responses;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShortUrlController(AppDbContext db, Hashids hashids) : ControllerBase
    {
        private readonly AppDbContext _db = db;
        private readonly Hashids _hashids = hashids;

        [HttpGet]
        public async Task<ActionResult<ShortUrlsResponse>> GetAsync(
            [FromQuery] long userId = 0,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default
        )
        {
            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var response = new ShortUrlsResponse { Page = page };
            if (userId <= 0)
            {
                response.ShortUrls = await _db.ShortUrls
                    .AsNoTracking()
                    .OrderByDescending(s => s.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);
            }
            else
            {
                response.ShortUrls = await _db.ShortUrls
                    .AsNoTracking()
                    .Where(s => s.UserId == userId)
                    .OrderByDescending(s => s.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);
            }
            response.Count = ((List<ShortUrl>)response.ShortUrls).Count;

            return Ok(response);
        }

        [HttpGet("{id:long}", Name = nameof(GetShortUrlByIdAsync))]
        public async Task<ActionResult<ShortUrl>> GetShortUrlByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var shortUrl = await _db.ShortUrls.FindAsync([id], cancellationToken);
            if (shortUrl == null)
                return NotFound();

            return Ok(shortUrl);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateShortUrlAsync(CreateShortUrlDto dto, CancellationToken cancellationToken = default)
        {
            var shortUrl = new ShortUrl
            {
                OriginalUrl = dto.OriginalUrl,
                ExpirationDateTime = dto.ExpirationDateTime,
                ClickLimit = dto.ClickLimit,
                UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
            };
            await _db.ShortUrls.AddAsync(shortUrl, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
            shortUrl.ShortCode = _hashids.EncodeLong(shortUrl.Id);
            await _db.SaveChangesAsync(cancellationToken);

            return CreatedAtRoute(nameof(GetShortUrlByIdAsync), new { id = shortUrl.Id }, shortUrl);
        }

        [HttpPatch("{id:long}")]
        [Authorize]
        public async Task<IActionResult> UpdateShortUrlAsync(long id, UpdateShortUrlDto dto, CancellationToken cancellationToken = default)
        {
            var shortUrl = await _db.ShortUrls.FindAsync([id], cancellationToken);
            if (shortUrl == null)
                return NotFound("Short URL not found");

            if (!User.IsAdminOrOwner(shortUrl.UserId))
                return Forbid();

            if (!string.IsNullOrEmpty(dto.OriginalUrl))
                shortUrl.OriginalUrl = dto.OriginalUrl;
            if (dto.ExpirationDateTime.HasValue)
                shortUrl.ExpirationDateTime = dto.ExpirationDateTime;
            if (dto.ClickLimit.HasValue)
                shortUrl.ClickLimit = dto.ClickLimit.Value;
            if (dto.ResetExpirationDateTime)
                shortUrl.ExpirationDateTime = null;

            shortUrl.UpdateDateTime = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);

            return Ok(shortUrl);
        }

        [HttpDelete("{id:long}")]
        [Authorize]
        public async Task<IActionResult> DeleteShortUrlByIdAsync(long id, CancellationToken cancellationToken = default)
        {
            var shortUrl = await _db.ShortUrls.FindAsync([id], cancellationToken);
            if (shortUrl == null)
                return NotFound();

            if (!User.IsAdminOrOwner(shortUrl.UserId))
                return Forbid();

            _db.ShortUrls.Remove(shortUrl);

            await _db.ClickInfos.Where(c => c.ShortUrlId == id).ExecuteDeleteAsync(cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}