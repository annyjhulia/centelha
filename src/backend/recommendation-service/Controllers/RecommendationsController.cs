using Microsoft.AspNetCore.Mvc;
using RecommendationService.Models;
using RecommendationService.Services;

namespace RecommendationService.Controllers;

[ApiController]
[Route("recommendations")]
[Produces("application/json")]
public sealed class RecommendationsController(IRecommendationOrchestrator orchestrator) : ControllerBase
{
    /// <summary>
    /// User top-N, optionally re-ranked by proximity to the given point (lat, lon).
    /// Without lat/lon → original KNN ranking. The <c>geoWeight</c> parameter
    /// (α ∈ [0,1]) sobrescreve o default do appsettings.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<RecommendationsApiResponse>> Get(
        [FromQuery] string? userId,
        [FromQuery] int top = 10,
        [FromQuery] double? lat = null,
        [FromQuery] double? lon = null,
        [FromQuery] double? geoWeight = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return BadRequest(new { error = "userId is required." });
        if (top <= 0 || top > 50)
            return BadRequest(new { error = "top deve estar entre 1 e 50." });

        Coordinates? userLocation = null;
        if (lat.HasValue && lon.HasValue)
        {
            if (Math.Abs(lat.Value) > 90 || Math.Abs(lon.Value) > 180)
                return BadRequest(new { error = "lat ∈ [-90,90], lon ∈ [-180,180]." });
            userLocation = new Coordinates(lat.Value, lon.Value);
        }

        var result = await orchestrator.GetAsync(userId, top, userLocation, geoWeight, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Compares the top-N WITHOUT and WITH geographic re-ranking, side by side. Useful for the panel
    /// avaliar o impacto da Fase 2 sem precisar comparar duas chamadas manualmente.
    /// Requires lat/lon (without them, there is nothing to compare).
    /// </summary>
    [HttpGet("compare-geo")]
    public async Task<ActionResult<GeoComparisonResponse>> Compare(
        [FromQuery] string? userId,
        [FromQuery] double? lat,
        [FromQuery] double? lon,
        [FromQuery] int top = 10,
        [FromQuery] double? geoWeight = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return BadRequest(new { error = "userId is required." });
        if (!lat.HasValue || !lon.HasValue)
            return BadRequest(new { error = "lat and lon are required for the comparison." });
        if (top <= 0 || top > 50)
            return BadRequest(new { error = "top deve estar entre 1 e 50." });

        var result = await orchestrator.CompareAsync(
            userId, top, new Coordinates(lat.Value, lon.Value), geoWeight, cancellationToken);
        return Ok(result);
    }
}
