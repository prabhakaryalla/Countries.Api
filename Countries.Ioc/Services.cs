using Countries.Contracts.Interfaces;
using Countries.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Countries.Ioc
{
    public static class Services
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
           
            services.AddHttpClient<IRestCountriesService, RestCountriesService>();
            return services;
        }
    }
}
