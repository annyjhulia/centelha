namespace TrainingPipeline.Models;

/// <summary>
/// Interaction as it comes from GET /interactions of the Database API. Mirrors the document
/// from MongoDB (optional fields per event type).
/// </summary>
public sealed record RawInteraction(
    string UserId,
    string Type,
    DateTime CreatedAt,
    string? EventId,
    string? SessionId,
    long? DurationMs,
    string? SearchTerm,
    string? FromScreen,
    string? ToScreen,
    bool? Value);
