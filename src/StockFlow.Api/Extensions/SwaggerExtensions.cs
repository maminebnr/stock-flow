using Microsoft.OpenApi;
namespace StockFlow.Api.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(o =>
        {
            o.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "StockFlow API",
                Version = "v1",
                Description = "Gestion de stock : catalogue, mouvements, statistiques"
            });
            o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Collez l'access token, sans le mot Bearer"
            });
            o.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document)] = []
            });
            // Les commentaires /// des controllers
            o.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "StockFlow.Api.xml"));
        });
        return services;
    }
}