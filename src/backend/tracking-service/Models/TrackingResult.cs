namespace TrackingService.Models;

/// <summary>
/// Result of processing an event: success, or a validation failure with the
/// corresponding message (mapped to 400 Bad Request by the controller).
/// </summary>
public sealed record TrackingResult(bool Success, string? Error)
{
    public static TrackingResult Ok() => new(true, null);
    public static TrackingResult Invalid(string error) => new(false, error);
}
