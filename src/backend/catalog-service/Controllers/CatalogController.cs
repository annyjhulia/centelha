using CatalogService.Models;
using CatalogService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Controllers;

[ApiController]
[Route("catalog")]
public sealed class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet("shows")]
    public async Task<ActionResult<ShowsListResponse>> GetShows(
        [FromQuery] string? query,
        [FromQuery] string? genre)
    {
        try
        {
            var result = await _catalogService.GetShowsAsync(query, genre);
            return Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "Database API is currently unavailable." });
        }
    }

    [HttpGet("shows/upcoming")]
    public async Task<ActionResult<IEnumerable<ShowSummary>>> GetUpcomingShows()
    {
        try
        {
            var result = await _catalogService.GetUpcomingShowsAsync();
            return Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "Database API is currently unavailable." });
        }
    }

    [HttpGet("shows/{id:guid}")]
    public async Task<ActionResult<ShowDetail>> GetShowById(Guid id)
    {
        ShowDetail? show;
        try
        {
            show = await _catalogService.GetShowByIdAsync(id);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "Database API is currently unavailable." });
        }

        if (show is null)
        {
            return NotFound(new { message = "Show not found." });
        }

        return Ok(show);
    }
}
