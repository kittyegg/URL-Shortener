using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using URL_Shortener.DTO;
using URL_Shortener.Models;
using HashidsNet;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using URL_Shortener.Enums;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("shortUrl")]
    public class ShortUrlController(AppDbContext db, Hashids hashids) : ControllerBase
    {
        private readonly AppDbContext _db = db;
        private readonly Hashids _hashids = hashids;

        // todo: добавить пагинацию
        [HttpGet("all")]
        public async Task<IActionResult> GetAll() =>
            Ok(await _db.ShortUrls.ToListAsync());

        [HttpGet("{id:long}", Name = nameof(GetShortUrlByIdAsync))]
        public async Task<IActionResult> GetShortUrlByIdAsync(long id)
        {
            var shortUrl = await _db.ShortUrls.FindAsync(id);
            if (shortUrl == null)
                return NotFound();

            return Ok(shortUrl);
        }

        // todo: добавить пагинацию
        [HttpGet("by-user-id/{userId:long}")]
        public async Task<IActionResult> GetByUserIdAsync(long userId)
        {
            var shortUrls = await _db.ShortUrls.Where(s => s.UserId == userId).ToListAsync();
            if (shortUrls.Count == 0)
                return NotFound();

            return Ok(shortUrls);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateShortUrlAsync(CreateShortUrlDto dto)
        {
            var shortUrl = new ShortUrl
            {
                OriginalUrl = dto.OriginalUrl,
                ExpirationDateTime = dto.ExpirationDateTime,
                ClickLimit = dto.ClickLimit,
                UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
            };
            await _db.ShortUrls.AddAsync(shortUrl);
            await _db.SaveChangesAsync();
            shortUrl.ShortCode = _hashids.EncodeLong(shortUrl.Id);
            await _db.SaveChangesAsync();

            return CreatedAtRoute(nameof(GetShortUrlByIdAsync), new { id = shortUrl.Id }, shortUrl);
        }

        [HttpPatch("{id:long}")]
        [Authorize]
        public async Task<IActionResult> UpdateShortUrlAsync(long id, UpdateShortUrlDto dto)
        {
            var shortUrl = await _db.ShortUrls.FindAsync(id);
            if (shortUrl == null)
                return NotFound("Short URL not found");

            if (User.FindFirstValue(ClaimTypes.Role) != UserRoles.Admin ||
                !long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out long userId) || userId != shortUrl.UserId)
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

            await _db.SaveChangesAsync();

            return Ok(shortUrl);
        }

        [HttpDelete("{id:long}")]
        [Authorize]
        public async Task<IActionResult> DeleteShortUrlByIdAsync(long id)
        {
            var shortUrl = await _db.ShortUrls.FindAsync(id);
            if (shortUrl == null)
                return NotFound();

            if (User.FindFirstValue(ClaimTypes.Role) != UserRoles.Admin ||
                !long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out long userId) || userId != shortUrl.UserId)
                return Forbid();

            _db.ShortUrls.Remove(shortUrl);

            await _db.ClickInfos.Where(c => c.ShortUrlId == id).ExecuteDeleteAsync();
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}