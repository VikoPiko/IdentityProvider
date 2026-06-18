using System.Text.Json.Serialization;

namespace IdentityProvider.Infrastructure.Security
{
    public sealed record IdToken
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("email")]
        public required string Email { get; set; }

        [JsonPropertyName("aud")]
        public required string Audience { get; set; }

        [JsonPropertyName("sub")]
        public required string Subject { get; set; }

        [JsonPropertyName("iat")]
        public long IssuedAt { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        [JsonPropertyName("exp")]
        public long ExpiresAt { get; set; } = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(); // 1 hour - 3600 seconds
    }
}
