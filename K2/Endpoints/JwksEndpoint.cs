using K2.Application.Jwks;

namespace K2.Endpoints
{
    public static class JwksEndpoint
    {
        public static IEndpointRouteBuilder MapJwksEndpoint(this IEndpointRouteBuilder app)
        {
            app.MapGet("/.well-known/jwks.json", (JwksDiscoveryDocumentBuilder builder) =>
            {
                var document = builder.Build();

                return Results.Ok(document);
            })
                .AllowAnonymous();

            return app;
        }
    }
}
