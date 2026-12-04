using TrackingService.Models;

namespace TrackingService.Services;

/// <summary>
/// Validation of the behavioral events received from the app. Ensures the "type" is
/// known and that the required fields of each type are present before
/// forwarding to persistence (DoD: "Invalid events handled").
/// </summary>
public static class InteractionValidator
{
    /// <returns>Error message describing the problem, or <c>null</c> if the event is valid.</returns>
    public static string? Validate(TrackingEventRequest request)
    {
        if (request is null)
            return "Request body is missing.";

        if (string.IsNullOrWhiteSpace(request.Type))
            return "Field 'type' is required.";

        if (!InteractionType.All.Contains(request.Type))
            return $"Invalid event type: '{request.Type}'.";

        switch (request.Type)
        {
            case InteractionType.View:
            case InteractionType.Click:
            case InteractionType.BuyLink:
                if (string.IsNullOrWhiteSpace(request.EventId))
                    return $"Field 'eventId' is required for the '{request.Type}'.";
                break;

            case InteractionType.Dwell:
                if (string.IsNullOrWhiteSpace(request.EventId))
                    return "Field 'eventId' is required for the 'dwell'.";
                if (request.DurationMs is null or <= 0)
                    return "Field 'durationMs' must be greater than zero for the 'dwell' event.";
                break;

            case InteractionType.Favorite:
                if (string.IsNullOrWhiteSpace(request.EventId))
                    return "Field 'eventId' is required for the 'favorite'.";
                if (request.Value is null)
                    return "Field 'value' (bool) is required for the 'favorite' event.";
                break;

            case InteractionType.Search:
                if (string.IsNullOrWhiteSpace(request.SearchTerm))
                    return "Field 'searchTerm' is required for the 'search' event.";
                break;
        }

        return null;
    }
}
