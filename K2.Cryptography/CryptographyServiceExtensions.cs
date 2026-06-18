using K2.Cryptography.Oidc.Jwks;
using Microsoft.Extensions.DependencyInjection;

namespace K2.Cryptography
{
    public static class CryptographyServiceExtensions
    {
        public static IServiceCollection AddCryptographyLayer(this IServiceCollection services)
        {
            services.AddSingleton<SigningKeyProvider>();

            return services;
        }
    }
}
