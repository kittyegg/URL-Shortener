namespace URL_Shortener.Settings
{
    public class CloudflareTurnstileSettings
    {
        public const string SECTION_NAME = nameof(CloudflareTurnstileSettings);

        public string SecretKey { get; set; } = string.Empty;

        public bool Enabled { get; set; } = false;
    }
}
