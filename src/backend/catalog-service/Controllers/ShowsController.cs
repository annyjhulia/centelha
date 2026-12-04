using CatalogService.Clients;
using CatalogService.Models;
using Microsoft.AspNetCore.Mvc;

namespace CatalogService.Controllers;

/// <summary>Endpoints for browsing cultural shows.</summary>
[ApiController]
[Route("shows")]
[Produces("application/json")]
public class ShowsController(IDatabaseApiClient databaseApiClient) : ControllerBase
{
    /// <summary>
    /// Lists shows with optional filters and pagination.
    /// </summary>
    /// <remarks>
    /// Supported filters:
    /// - **title**: partial, case-insensitive search on the show title.
    /// - **genre**: partial, case-insensitive match on genre name (e.g. "Musical", "Drama").
    /// - **startDate**: only shows whose start date is on or after this value.
    /// - **endDate**: only shows whose end date is on or before this value (open-ended shows are included).
    /// - **aventuraProduction**: `true` to return only Aventura Teatros productions.
    /// - **page** / **pageSize**: 1-based pagination; pageSize is clamped to [1, 100].
    ///
    /// Example: `GET /shows?genre=Musical&amp;aventuraProduction=true&amp;page=1&amp;pageSize=5`
    /// </remarks>
    /// <param name="query">Filter and pagination parameters.</param>
    /// <returns>Paginated list of shows matching the given filters.</returns>
    /// <response code="200">Returns the paginated list of shows.</response>
    /// <response code="502">Database API is unavailable.</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ShowResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetShows([FromQuery] ShowsQueryParams query)
    {
        try
        {
            var result = await databaseApiClient.GetShowsAsync(query);
            return Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "Database API is currently unavailable." });
        }
    }

    /// <summary>Returns a show by the historical item id used by recommendation models.</summary>
    /// <response code="200">Returns the show mapped to the source item id.</response>
    /// <response code="404">Show was not found.</response>
    /// <response code="502">Database API is unavailable.</response>
    [HttpGet("source/{sourceItemId:int}")]
    [ProducesResponseType(typeof(ShowResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetShowBySourceItemId(int sourceItemId)
    {
        try
        {
            var result = await databaseApiClient.GetShowBySourceItemIdAsync(sourceItemId);
            return result is null ? NotFound() : Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "Database API is currently unavailable." });
        }
    }

    /// <summary>Returns a single show with real catalog details.</summary>
    /// <response code="200">Returns the show details.</response>
    /// <response code="404">Show was not found.</response>
    /// <response code="502">Database API is unavailable.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ShowDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetShowById(Guid id)
    {
        try
        {
            var result = await databaseApiClient.GetShowByIdAsync(id);
            return result is null
                ? NotFound(new { message = "Show not found." })
                : Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "Database API is currently unavailable." });
        }
    }

    /// <summary>
    /// Lists shows that have at least one future session, ordered by the next session date.
    /// </summary>
    /// <response code="200">Returns the paginated list of upcoming shows.</response>
    /// <response code="502">Database API is unavailable.</response>
    [HttpGet("upcoming")]
    [ProducesResponseType(typeof(PagedResult<ShowResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetUpcomingShows([FromQuery] ShowsQueryParams query)
    {
        try
        {
            var result = await databaseApiClient.GetUpcomingShowsAsync(query);
            return Ok(result);
        }
        catch (HttpRequestException)
        {
            return StatusCode(StatusCodes.Status502BadGateway, new { error = "Database API is currently unavailable." });
        }
    }
}
