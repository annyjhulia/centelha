using DatabaseApi.Models.Dtos;
using DatabaseApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseApi.Controllers;

/// <summary>
/// Internal CRUD of the "recommendations" collection. GET serves inference (O(1) lookup) and
/// POST /bulk is used by the training-pipeline PublisherStage at the end of each promoted run.
/// </summary>
[ApiController]
[Route("recommendations")]
[Produces("application/json")]
public sealed class RecommendationsController(IUserRecommendationsRepository repository) : ControllerBase
{
    [HttpGet("{userId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(string userId, CancellationToken cancellationToken)
    {
        var doc = await repository.GetByIdAsync(userId, cancellationToken);
        return doc is null ? NotFound() : Ok(doc);
    }

    [HttpPost("bulk")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpsertBulk(
        [FromBody] UpsertUserRecommendationsRequest request, CancellationToken cancellationToken)
    {
        if (request?.Documents is null || request.Documents.Count == 0)
            return BadRequest(new { message = "Lista de documentos vazia." });

        await repository.UpsertManyAsync(request.Documents, cancellationToken);
        return NoContent();
    }
}
