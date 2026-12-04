namespace DatabaseApi.Models.Dtos;

/// <summary>
/// Input payload of the POST /interactions endpoint. Mirrors the collection document
/// "interactions" — the UserId here already comes pseudonymized by the Tracking Service
/// (the Database API does NOT pseudonymize, it only persists).
/// </summary>
public sealed class CreateInteractionRequest
{
    public string? UserId { get; init; }
    public string? Type { get; init; }
    public string? EventId { get; init; }
    public string? SessionId { get; init; }
    public long? DurationMs { get; init; }
    public string? SearchTerm { get; init; }
    public string? FromScreen { get; init; }
    public string? ToScreen { get; init; }
    public bool? Value { get; init; }
    public DateTime? CreatedAt { get; init; }
}
