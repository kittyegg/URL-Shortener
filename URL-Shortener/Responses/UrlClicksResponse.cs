using URL_Shortener.Models;

namespace URL_Shortener.Responses
{
    public class UrlClicksResponse
    {
        public IEnumerable<ClickInfo> Clicks { get; set; } = null!;

        public int Page { get; set; }

        public int Count { get; set; }
    }
}
