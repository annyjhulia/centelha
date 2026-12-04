namespace DatabaseApi.Models.Dtos;

/// <summary>
/// Response of GET /interactions. Mirrors the collection document, with createdAt as DateTime
/// so the .NET client can deserialize it directly. Without the _id, which is an implementation detail.
/// </summary>
public sealed record InteractionDto(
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
