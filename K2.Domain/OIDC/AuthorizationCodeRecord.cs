namespace K2.Domain.OIDC
{
    public sealed class AuthorizationCodeRecord
    {
        public required string Code { get; init; }
        public required string ClientId { get; init; }
        public required string RedirectUri { get; init; }
        public required string Scope { get; init; }
        public required string Nonce { get; init; }
        public required string Subject { get; init; }

        public DateTimeOffset ExpiresAt { get; init; }
        public bool Used { get; set; }
    }
}
