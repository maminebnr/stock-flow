using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.Application.Interfaces;
using StockFlow.Application.Mapping;
using StockFlow.Application.Services;
using StockFlow.Application.Settings;
namespace StockFlow.Application;

public static class DependencyInjection
{
    public static void AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddAutoMapper(cfg => cfg.LicenseKey = config["AutoMapper:LicenseKey"],
        typeof(MappingProfile));
        services.AddMemoryCache();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddOptions<JwtSettings>()
.Bind(config.GetSection(JwtSettings.Section))
.ValidateDataAnnotations()
.ValidateOnStart();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
    }
}