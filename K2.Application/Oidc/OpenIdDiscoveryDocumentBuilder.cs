namespace K2.Application.Oidc
{
    public sealed class OpenIdDiscoveryDocumentBuilder
    {
        public OpenIdDiscoveryDocument Build(string issuer)
        {
            issuer = issuer.TrimEnd('/');

            return new OpenIdDiscoveryDocument
            {
                Issuer = issuer,

                AuthorizationEndpoint = $"{issuer}/api/auth/authorize",
                TokenEndpoint = $"{issuer}/api/auth/token",
                UserInfoEndpoint = $"{issuer}/api/auth/userinfo",
                JwksUri = $"{issuer}/.well-known/jwks.json",
                RevocationEndpoint = $"{issuer}/api/auth/revocation",
                EndSessionEndpoint = $"{issuer}/api/auth/logout",

                ResponseTypesSupported = ["code"],

                GrantTypesSupported =
                [
                    "authorization_code",
                    "refresh_token"
                ],

                SubjectTypesSupported = ["public"],

                IdTokenSigningAlgValuesSupported = ["RS256"],

                ScopesSupported =
                [
                    "openid",
                    "profile",
                    "email",
                    "offline_access"
                ],

                TokenEndpointAuthMethodsSupported =
                [
                    "none",
                    "client_secret_basic",
                    "client_secret_post"
                ],

                ClaimsSupported =
                [
                    "sub",
                    "name",
                    "email",
                    "email_verified"
                ],

                CodeChallengeMethodsSupported =
                [
                    "S256"
                ]
            };
        }
    }
}
