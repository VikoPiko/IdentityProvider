using System.Text.Json.Serialization;

namespace K2.Application.Jwks
{
    public class JwksDiscoveryDocument
    {
        [JsonPropertyName("keys")]
        public required JwksKey[] Keys { get; init; }
    }
}
