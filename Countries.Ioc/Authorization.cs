using Countries.Controllers.Policies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Countries.Ioc
{
    public static class Authorization
    {
        public static IServiceCollection AddAuthorizations(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                options.AddPolicy(PolicyType.RequestId, policy => policy.Requirements.Add(new RequestIdRequirement()));
            });

            services.AddSingleton<IAuthorizationHandler, RequestIdHandler>();

            return services;
        }
    }
}
