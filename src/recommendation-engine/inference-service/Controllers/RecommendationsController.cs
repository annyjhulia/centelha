using InferenceService.Models;
using InferenceService.Services;
using Microsoft.AspNetCore.Mvc;

namespace InferenceService.Controllers;

[ApiController]
[Route("recommendations")]
public sealed class RecommendationsController : ControllerBase
{
    private readonly IRecommendationService _service;

    public RecommendationsController(IRecommendationService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<RecommendationsResponse>> Get(
        [FromQuery] string? userId,
        [FromQuery] int top = 10,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return BadRequest(new { error = "userId is required." });
        if (top <= 0 || top > 50)
            return BadRequest(new { error = "top deve estar entre 1 e 50." });

        var result = await _service.RecommendAsync(userId, top, cancellationToken);
        return Ok(result);
    }
}
