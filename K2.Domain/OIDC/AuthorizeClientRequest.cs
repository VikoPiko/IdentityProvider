using System.Text.Json.Serialization;

namespace K2.Domain.OIDC
{
    public sealed class AuthorizeClientRequest
    {
        [JsonPropertyName("client_id")]
        public required string ClientId { get; set; }

        [JsonPropertyName("response_code")]
        public required string ResponseCode { get; set; }

        [JsonPropertyName("redirect_uri")]
        public required string RedirectUri { get; set; }

        [JsonPropertyName("scope")]
        public required string Scope { get; set; }

        [JsonPropertyName("state")]
        public required string State { get; set; }

        [JsonPropertyName("nonce")]
        public required string Nonce { get; set; }

        [JsonPropertyName("code_challenge")]
        public required string CodeChallenge { get; set; }

        [JsonPropertyName("code_challenge_method")]
        public required string CodeChallengeMethod { get; set; } = "S256";
    }
}
