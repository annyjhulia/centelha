using TrackingService.Models;

namespace TrackingService.Services;

/// <summary>Orchestrates validation, pseudonymization and forwarding of an event.</summary>
public interface IInteractionService
{
    /// <param name="subject">Real user identifier (JWT "sub" claim).</param>
    Task<TrackingResult> RecordAsync(
        string subject, TrackingEventRequest request, CancellationToken cancellationToken);
}
