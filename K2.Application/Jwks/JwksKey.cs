using System.Text.Json.Serialization;

namespace K2.Application.Jwks
{
    public sealed class JwksKey
    {
        [JsonPropertyName("kid")]
        public required string KeyId { get; init; }

        [JsonPropertyName("kty")]
        public required string KeyType { get; init; }

        [JsonPropertyName("alg")]
        public required string Algorithm { get; init; }

        [JsonPropertyName("e")]
        public required string Exponent { get; init; }

        [JsonPropertyName("use")]
        public required string Use { get; init; } // sig for Signatures and enc for Encryption

        [JsonPropertyName("n")]
        public required string Modulus { get; init; }
    }
}
