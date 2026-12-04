using DatabaseApi.Models;
using DatabaseApi.Models.Dtos;
using DatabaseApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DatabaseApi.Controllers;

[ApiController]
[Route("interactions")]
public class InteractionsController(IInteractionRepository repository) : ControllerBase
{
    private static readonly HashSet<string> ValidTypes =
        ["view", "click", "dwell", "search", "favorite", "buyLink"];

    /// <summary>Persists a user interaction event in MongoDB.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Interaction), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] InteractionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.UserId))
            return BadRequest(new { error = "userId is required." });

        if (!ValidTypes.Contains(request.Type))
            return BadRequest(new
            {
                error = $"Invalid type: '{request.Type}'.",
                allowed = ValidTypes
            });

        if (request.Type is "view" or "click" or "dwell" or "favorite" or "buyLink"
            && string.IsNullOrWhiteSpace(request.EventId))
            return BadRequest(new { error = $"{request.Type} requer eventId." });

        if (request.Type == "favorite" && request.Value is null)
            return BadRequest(new { error = "favorite requer value." });

        if (request.Type == "dwell" && (request.DurationMs is null || request.DurationMs <= 0))
            return BadRequest(new { error = "dwell requer durationMs positivo." });

        if (request.Type == "search" && string.IsNullOrWhiteSpace(request.SearchTerm))
            return BadRequest(new { error = "search requer searchTerm." });

        var interaction = new Interaction
        {
            UserId = request.UserId,
            Type = request.Type,
            CreatedAt = DateTime.UtcNow,
            SessionId = request.SessionId,
            EventId = request.EventId,
            DurationMs = request.DurationMs,
            SearchTerm = request.SearchTerm,
            FromScreen = request.FromScreen,
            ToScreen = request.ToScreen,
            Value = request.Value
        };

        await repository.InsertAsync(interaction);

        return Created($"/interactions/{interaction.Id}", interaction);
    }

    /// <summary>
    /// Returns interactions for batch processing by the recommendation engine.
    /// Parameters: since (UTC, optional) and limit (1–5000, default 1000).
    /// </summary>
    [HttpGet("export")]
    [ProducesResponseType(typeof(IEnumerable<Interaction>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Export(
        [FromQuery] DateTime? since,
        [FromQuery] int limit = 1000)
    {
        var interactions = await repository.GetForExportAsync(since, limit);
        return Ok(interactions);
    }
}
