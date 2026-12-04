using MongoDB.Bson.Serialization.Attributes;

namespace DatabaseApi.Models;

/// <summary>
/// Document of the "recommendations" collection: 1 doc per user, pre-computed by the
/// training-pipeline. _id is the pseudonymized userId itself, which gives O(1) lookup
/// on the read path (RNF01 — ≤300 ms p95).
///
/// A special reserved _id, "__popular__", holds the global popularity top-N,
/// used as a cold-start fallback when the target user has no document of its own.
/// </summary>
public class UserRecommendations
{
    /// <summary>Pseudonymized userId, or "__popular__" for the global popularity doc.</summary>
    [BsonId]
    public required string Id { get; set; }

    /// <summary>"item-based" for users with history; "popularity" for the global cold-start.</summary>
    [BsonElement("strategy")]
    public required string Strategy { get; set; }

    /// <summary>Version / id of the run that produced this document (tracks who produced what).</summary>
    [BsonElement("modelVersion")]
    public required string ModelVersion { get; set; }

    [BsonElement("items")]
    public required List<RecommendationItem> Items { get; set; }

    [BsonElement("generatedAt")]
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
}
