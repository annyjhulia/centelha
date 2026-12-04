using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DatabaseApi.Models;

/// <summary>
/// User behavioral interaction document, stored in the MongoDB "interactions" collection.
/// Schema-on-read: not every optional field is populated for every interaction type
/// (ex: "search" usa searchTerm; "dwell" usa durationMs; "favorite" usa value).
/// </summary>
public class Interaction
{
    // [BsonId] = this property is the document _id.
    // [BsonRepresentation(BsonType.ObjectId)] = in Mongo it is an ObjectId,
    // but in C# we expose it as a string to ease JSON serialization.
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    // [BsonElement("userId")] = the field name IN BSON.
    // Without this the driver would use "UserId" (PascalCase) in the document.
    // We force camelCase to be idiomatic in JSON.
    [BsonElement("userId")]
    public required string UserId { get; set; }

    [BsonElement("type")]
    public required string Type { get; set; }  // "view" | "click" | "dwell" | "search" | "favorite" | "buyLink"

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("sessionId")]
    public string? SessionId { get; set; }

    // ---- Optional fields (present only in some interaction types) ----

    [BsonElement("eventId")]
    [BsonIgnoreIfNull]  // se for null no C#, NÃO grava o campo no documento (mantém o doc enxuto)
    public string? EventId { get; set; }

    [BsonElement("durationMs")]
    [BsonIgnoreIfNull]
    public long? DurationMs { get; set; }

    [BsonElement("searchTerm")]
    [BsonIgnoreIfNull]
    public string? SearchTerm { get; set; }

    [BsonElement("fromScreen")]
    [BsonIgnoreIfNull]
    public string? FromScreen { get; set; }

    [BsonElement("toScreen")]
    [BsonIgnoreIfNull]
    public string? ToScreen { get; set; }

    // true = favorite / false = unfavorite (only for the "favorite" type).
    [BsonElement("value")]
    [BsonIgnoreIfNull]
    public bool? Value { get; set; }
}
