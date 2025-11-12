using Countries.Contracts.Configuration;
using Countries.Contracts.Interfaces;
using Countries.Controllers.Policies;
using Countries.OpenApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Countries.Ioc
{
    public static class Configuration
    {
        public static IServiceCollection AddConfigurations(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IClientConfiguration, ClientConfiguration>();
            services.Configure<ConfigurationSettings>(configuration);
            services.Configure<ApiInfo>(configuration);

            return services;
        }
    }
}
