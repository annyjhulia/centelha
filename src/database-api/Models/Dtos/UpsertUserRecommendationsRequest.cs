namespace DatabaseApi.Models.Dtos;

/// <summary>
/// Payload used by the training-pipeline PublisherStage to write (bulk upsert)
/// the recommendations of a run. Each list item is a complete collection document.
/// </summary>
public sealed class UpsertUserRecommendationsRequest
{
    public required IReadOnlyList<UserRecommendationsPayload> Documents { get; init; }
}

public sealed class UserRecommendationsPayload
{
    public required string UserId { get; init; }
    public required string Strategy { get; init; }
    public required string ModelVersion { get; init; }
    public required IReadOnlyList<RecommendationItemPayload> Items { get; init; }
}

public sealed record RecommendationItemPayload(string ItemId, double Score, int Rank);
