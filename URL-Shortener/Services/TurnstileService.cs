using Microsoft.Extensions.Options;
using System.Text.Json.Serialization;
using URL_Shortener.Settings;

namespace URL_Shortener.Services
{
    public class TurnstileService(HttpClient httpClient, IOptions<CloudflareTurnstileSettings> turnstileSettings)
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly CloudflareTurnstileSettings _turnstileSettings = turnstileSettings.Value;

        public async Task<bool> VerifyTokenAsync(string token, CancellationToken cancellationToken = default)
        {
            if (!_turnstileSettings.Enabled)
                return true;

            if (string.IsNullOrWhiteSpace(token))
                return false;

            using var response = await _httpClient.PostAsJsonAsync("https://challenges.cloudflare.com/turnstile/v0/siteverify", new
            {
                secret = _turnstileSettings.SecretKey,
                response = token
            }, cancellationToken);

            response.EnsureSuccessStatusCode();
            var verificationResult = await response.Content.ReadFromJsonAsync<TurnstileResponse>(
                cancellationToken: cancellationToken
            );

            return verificationResult?.Success ?? false;
        }

        private class TurnstileResponse
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }
        }
    }
}
