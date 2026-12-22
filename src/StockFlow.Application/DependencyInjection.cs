using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockFlow.Application.Interfaces;
using StockFlow.Application.Mapping;
using StockFlow.Application.Services;
namespace StockFlow.Application;

public static class DependencyInjection
{
    public static void AddApplicationServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddAutoMapper(cfg => cfg.LicenseKey = config["AutoMapper:LicenseKey"],
        typeof(MappingProfile));
        services.AddScoped<IProductService, ProductService>();
    }
}