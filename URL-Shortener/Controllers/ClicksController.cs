using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace URL_Shortener.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClicksController(AppDbContext db) : ControllerBase
    {
        private readonly AppDbContext _db = db;

        [HttpGet("{id:long}", Name = nameof(GetClickInfoByIdAsync))]
        public async Task<IActionResult> GetClickInfoByIdAsync(long id)
        {
            var clickInfo = await _db.ClickInfos.FindAsync(id);
            if (clickInfo == null)
                return NotFound();

            return Ok(clickInfo);
        }

        [HttpGet("byShortUrl/{shortUrlId:long}")]
        public async Task<IActionResult> GetByShortUrlIdAsync(long shortUrlId)
        {
            var clickInfos = await _db.ClickInfos.Where(c => c.ShortUrlId == shortUrlId).ToListAsync();

            return Ok(clickInfos);
        }
    }
}
