namespace TrackingService.Models;

/// <summary>
/// Behavioral event sent by the mobile app. Schema-on-read: each "type" uses
/// only the subset of fields relevant to it (see <see cref="Services.InteractionValidator"/>).
/// The user identifier does NOT come from the body — it is derived from the JWT and pseudonymized on the server.
/// </summary>
public sealed class TrackingEventRequest
{
    /// <summary>Tipo do evento: view | click | dwell | favorite | buyLink | search.</summary>
    public string? Type { get; init; }

    /// <summary>Id of the show associated with the event (when applicable).</summary>
    public string? EventId { get; init; }

    /// <summary>Groups events of the same browsing session.</summary>
    public string? SessionId { get; init; }

    /// <summary>Dwell time, in milliseconds (only for "dwell").</summary>
    public long? DurationMs { get; init; }

    /// <summary>Searched text (only for "search").</summary>
    public string? SearchTerm { get; init; }

    /// <summary>Origin screen (only for "click").</summary>
    public string? FromScreen { get; init; }

    /// <summary>Destination screen (only for "click").</summary>
    public string? ToScreen { get; init; }

    /// <summary>true = favorite, false = unfavorite (only for "favorite").</summary>
    public bool? Value { get; init; }
}
