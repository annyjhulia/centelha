using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TrackingService.Models;
using TrackingService.Services;

namespace TrackingService.Controllers;

[ApiController]
[Route("tracking")]
[Authorize]
[Produces("application/json")]
public sealed class InteractionsController(
    IInteractionService interactionService,
    ILogger<InteractionsController> logger) : ControllerBase
{
    /// <summary>
    /// Records a user behavioral event (view, click, dwell, favorite, buyLink, search).
    /// The user is identified by the JWT "sub" claim and pseudonymized before persistence.
    /// </summary>
    [HttpPost("interactions")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Track(
        [FromBody] TrackingEventRequest request, CancellationToken cancellationToken)
    {
        var subject = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(subject))
        {
            logger.LogWarning("Authenticated request without 'sub' claim — event discarded.");
            return Unauthorized(new { message = "Token without user identifier (claim 'sub')." });
        }

        var result = await interactionService.RecordAsync(subject, request, cancellationToken);
        if (!result.Success)
            return BadRequest(new { message = result.Error });

        // 202 Accepted: the event was accepted for processing. Telemetry is fire-and-forget;
        // the mobile client should not block navigation waiting for this response.
        return Accepted();
    }
}
