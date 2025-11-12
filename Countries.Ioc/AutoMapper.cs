using AutoMapper;
using Countries.Controllers.v1.Mapper;
using Countries.Services.Mapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Abstractions;

namespace Countries.Ioc
{
    public static class AutoMapper
    {
        public static IServiceCollection AddAutoMapper(this IServiceCollection services)
        {
            services.TryAddSingleton(provider => new MapperConfiguration(config =>
            {
                config.AddProfile(new CountryMapper());
                config.AddProfile(new CountriesControllerMapper());
            }, new NullLoggerFactory()).CreateMapper());

            return services;
        }
    }
}
