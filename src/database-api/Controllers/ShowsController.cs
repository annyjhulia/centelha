using DatabaseApi.Cache;
using DatabaseApi.Models.Dtos;
using DatabaseApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseApi.Controllers;

[ApiController]
[Route("shows")]
[Produces("application/json")]
public class ShowsController(IShowRepository showRepository, CatalogCache cache) : ControllerBase
{
    /// <summary>Lists cultural events with optional filters and pagination.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ShowDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetShows([FromQuery] ShowFilter filter)
    {
        // Caminho de leitura mais quente do catálogo e gargalo do teste de carga:
        // serve do cache quando possível, evitando a consulta cara ao Postgres sob pico.
        var result = await cache.GetOrSetAsync(
            $"shows:{FilterKey(filter)}",
            () => showRepository.GetShowsAsync(filter));
        return Ok(result);
    }

    /// <summary>Internal lookup used by backend services to resolve historical recommendation item IDs.</summary>
    [HttpGet("source/{sourceItemId:int}")]
    [ProducesResponseType(typeof(ShowDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetShowBySourceItemId(int sourceItemId)
    {
        var result = await cache.GetOrSetAsync(
            $"source:{sourceItemId}",
            () => showRepository.GetShowBySourceItemIdAsync(sourceItemId));
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Returns a single cultural event with venues, sessions and review aggregates.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ShowDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetShowById(Guid id)
    {
        var result = await cache.GetOrSetAsync(
            $"show:{id}",
            () => showRepository.GetShowByIdAsync(id));
        return result is null
            ? NotFound(new { message = "Show not found." })
            : Ok(result);
    }

    /// <summary>Lists events that have at least one future session, ordered by the next session date.</summary>
    [HttpGet("upcoming")]
    [ProducesResponseType(typeof(PagedResult<ShowDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetUpcomingShows([FromQuery] ShowFilter filter)
    {
        var result = await cache.GetOrSetAsync(
            $"upcoming:{FilterKey(filter)}",
            () => showRepository.GetUpcomingShowsAsync(filter));
        return Ok(result);
    }

    // Chave estável a partir dos filtros: normaliza texto e serializa cada campo,
    // de modo que requisições equivalentes compartilhem a mesma entrada de cache.
    private static string FilterKey(ShowFilter f) => string.Join(
        '|',
        f.Title?.ToLowerInvariant() ?? string.Empty,
        f.Genre?.ToLowerInvariant() ?? string.Empty,
        f.StartDate?.ToString("O") ?? string.Empty,
        f.EndDate?.ToString("O") ?? string.Empty,
        f.AventuraProduction?.ToString() ?? string.Empty,
        f.Page,
        f.PageSize);
}
