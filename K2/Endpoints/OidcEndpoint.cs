using K2.Application.Oidc;

namespace K2.Endpoints
{
    public static class OidcEndpoint
    {
        public static IEndpointRouteBuilder MapOidcDiscoveryEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/.well-known/openid-configuration", (HttpContext http, OpenIdDiscoveryDocumentBuilder builder) =>
            {
                var issuer = $"{http.Request.Scheme}://{http.Request.Host}";

                var document = builder.Build(issuer);

                return Results.Ok(document);
            })
                .AllowAnonymous();

            return app;
        }
    }
}
