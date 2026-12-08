using URL_Shortener.Models;

namespace URL_Shortener.Responses
{
    public record ShortUrlsResponse
    {
        public IEnumerable<ShortUrl> ShortUrls { get; set; } = null!;

        public int Page { get; set; }

        public int Count { get; set; }
    }
}
