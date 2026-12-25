using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.OutputCaching;
namespace StockFlow.Api.Extensions;
// À poser sur toute action qui modifie un produit ou son stock
public class EvictCatalogAttribute : ActionFilterAttribute
{
    public const string Tag = "products";
    public override async Task OnActionExecutionAsync(ActionExecutingContext context,
    ActionExecutionDelegate next)
    {
        var result = await next(); // exécute l'action
        if (result.Exception is not null) return; // échec : rien n'a changé
        var store = context.HttpContext.RequestServices.GetRequiredService<IOutputCacheStore>();
        await store.EvictByTagAsync(Tag, CancellationToken.None);
    }
}