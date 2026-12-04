namespace URL_Shortener.Models
{
    public class ClickInfo
    {
        public long Id { get; set; }
        public long ShortUrlId { get; set; }
        public DateTime ClickDateTime { get; set; } = DateTime.UtcNow;
    }
}
