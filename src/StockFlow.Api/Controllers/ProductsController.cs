using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockFlow.Api.Security;
using StockFlow.Application.Dtos;
using StockFlow.Application.Interfaces;
namespace StockFlow.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize]
[Produces("application/json")]
public class ProductsController(IProductService service) : ControllerBase
{
    /// <summary>Liste le catalogue. Accès public.</summary>
    /// <param name="search">Texte dans le nom, ou SKU exact.</param>
    /// <param name="activeOnly">true : seulement les produits actifs.</param>
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductReadDto>>> GetAll(
    [FromQuery] string? search, [FromQuery] bool activeOnly, CancellationToken ct)
    => Ok(await service.GetAllAsync(ct));
    /// <summary>Retourne un produit par son identifiant. Accès public.</summary>
    /// <response code="404">Le produit n'existe pas.</response>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProductReadDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductReadDto>> GetById(int id, CancellationToken ct)
    => Ok(await service.GetDetailsAsync(id, ct));
    /// <summary>Retourne le produit avec sa catégorie, ses fournisseurs et leurs prix d'achat.</summary>
    [HttpGet("{id:int}/details")]
    [ProducesResponseType<ProductDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailsDto>> GetDetails(int id, CancellationToken ct)
    => Ok(await service.GetDetailsAsync(id, ct));
    /// <summary>Liste les produits actifs sous leur seuil de réapprovisionnement.</summary>
    [HttpGet("low-stock")]
    public async Task<ActionResult<IReadOnlyList<ProductReadDto>>> GetLowStock(CancellationToken ct)
    => Ok(await service.GetLowStockAsync(ct));
    /// <summary>Crée un produit. Rôles : Manager, Admin.</summary>
    /// <remarks>Un stock initial supérieur à 0 crée un mouvement « Stock initial ».</remarks>
    /// <response code="201">Produit créé, adresse dans l'en-tête Location.</response>
    /// <response code="400">Format invalide (SKU, prix, longueur du nom…).</response>
    /// <response code="409">Ce SKU existe déjà.</response>
    [Authorize(Policy = Policies.CanManageCatalog)]
    [HttpPost]
    [ProducesResponseType<ProductReadDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductReadDto>> Create(ProductCreateDto dto, CancellationToken ct)
    {
        var created = await service.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id, version = "1.0" }, created);
    }
    /// <summary>Modifie un produit. La quantité ne change que par un mouvement.</summary>
    [Authorize(Policy = Policies.CanManageCatalog)]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, ProductUpdateDto dto, CancellationToken ct)
    {
        await service.UpdateAsync(id, dto, ct);
        return NoContent();
    }
    /// <summary>Supprime un produit sans historique. Rôle : Admin.</summary>
    /// <response code="409">Le produit a des mouvements : désactivez-le.</response>
    /*[Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
    await service.DeleteAsync(id, ct);
    return NoContent();
    }*/
}