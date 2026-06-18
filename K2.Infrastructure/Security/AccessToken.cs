using System.Text.Json.Serialization;

namespace IdentityProvider.Infrastructure.Security
{
    public sealed record AccessToken
    {
        [JsonPropertyName("iss")]
        public required string Issuer { get; set; }

        [JsonPropertyName("aud")]
        public required string Audience { get; set; }

        [JsonPropertyName("sub")]
        public required string Subject { get; set; }

        [JsonPropertyName("iat")]
        public long IssuedAt { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        [JsonPropertyName("exp")]
        public long ExpiresAt { get; set; } = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(); // 1 hour - 3600 seconds

        [JsonPropertyName("claims")]
        public Dictionary<string, string>? Claims { get; set; }

        [JsonPropertyName("scopes")]
        public required string Scopes { get; set; }
    }
}
