using K2.Application.Abstractions;
using K2.Infrastructure.Security;
using Microsoft.Extensions.DependencyInjection;

namespace K2.Infrastructure
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services)
        {
            services.AddTransient<IPasswordHasher, PasswordHasher>();

            return services;
        }
    }
}
