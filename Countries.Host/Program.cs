using Countries.Ioc;


WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

#region add web host configurations

//builder.Host.UseSerilog((ctx, config) => config.ReadFrom.Configuration(ctx.Configuration));
#endregion

#region add logging setup
//builder.Services.AddApiHttpLogging(httpLogging =>
//{
//    httpLogging.LoggingFields = ApiHttpLoggingFields.RequestBody | ApiHttpLoggingFields.ResponseBody;

//});
#endregion

#region  Add services to the container.
IServiceCollection services = builder.Services;

services.AddHttpContextAccessor();
services.AddOptions();
services.AddConfigurations(builder.Configuration);
services.AddAutoMapper();
services.AddServices();
services.AddManagers();
services.AddEndpointsApiExplorer();
services.AddSwaggerSettings();
services.AddControllerSettings();
services.AddAuthorizations();

services.Configure<RouteOptions>(routeOptions =>
{
    routeOptions.LowercaseUrls = true;
});

WebApplication app = builder.Build();
#endregion

#region configure the HTTP request pipeline
app.UseStaticFiles();
app.UseSwaggerSettings();
app.UseClientConfiguration();
//app.UseApiHttpLogging();
app.UseGlobalErrorHandler();
//app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

app.Run();

#endregion