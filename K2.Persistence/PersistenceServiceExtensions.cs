using Microsoft.Extensions.DependencyInjection;

namespace K2.Persistence
{
    public static class PersistenceServiceExtensions
    {
        public static IServiceCollection AddPersistenceLayer(this IServiceCollection services)
        {
            return services;
        }
    }
}
