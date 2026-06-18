using K2.Application.Auth.GetUsers;
using K2.Application.Auth.Login;
using K2.Application.Auth.Register;
using K2.Application.Jwks;
using K2.Application.Oidc;
using Microsoft.Extensions.DependencyInjection;

namespace K2.Application
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
        {
            services.AddScoped<RegisterHandler>();
            services.AddScoped<LoginHandler>();
            services.AddScoped<GetUsersHandler>();

            services.AddSingleton<OpenIdDiscoveryDocumentBuilder>();
            services.AddSingleton<JwksDiscoveryDocumentBuilder>();

            return services;
        }
    }
}
