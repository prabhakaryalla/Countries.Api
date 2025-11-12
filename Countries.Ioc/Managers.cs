using Countries.Contracts.Interfaces;
using Countries.Managers;
using Microsoft.Extensions.DependencyInjection;

namespace Countries.Ioc
{
    public static class Managers
    {
        public static IServiceCollection AddManagers(this IServiceCollection services)
        {
           
            services.AddScoped<IRestCountriesManager, RestCountriesManager>();
            return services;
        }
    }
}
