using Countries.Contracts.Interfaces;
using Countries.Managers;
using Countries.Middleware;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Countries.Ioc
{
    public static class Middlewares
    {
        public static WebApplication UseClientConfiguration(this WebApplication app)
        {
           
            app.UseMiddleware<ClientConfigurationMiddleware>();
            return app;
        }

        public static WebApplication UseGlobalErrorHandler(this WebApplication app)
        {

            app.UseMiddleware<GlobalErrorHandler>();
            return app;
        }
    }
}
