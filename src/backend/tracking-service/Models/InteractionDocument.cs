namespace TrackingService.Models;

/// <summary>
/// Payload sent to the Database API (POST /interactions) for persistence in the
/// interactions collection. Mirrors the Database API Interaction document; null fields are
/// omitted during serialization (see <see cref="Clients.DatabaseApiClient"/>).
/// </summary>
public sealed class InteractionDocument
{
    /// <summary>ALREADY pseudonymized user identifier (never the real id).</summary>
    public required string UserId { get; init; }
    public required string Type { get; init; }
    public string? EventId { get; init; }
    public string? SessionId { get; init; }
    public long? DurationMs { get; init; }
    public string? SearchTerm { get; init; }
    public string? FromScreen { get; init; }
    public string? ToScreen { get; init; }
    public bool? Value { get; init; }
    public DateTime CreatedAt { get; init; }
}
