namespace TrainingPipeline.Models;

/// <summary>Per-user top-N ready to upsert into the "recommendations" collection.</summary>
public sealed record GeneratedUserRecommendations(
    string UserId,
    string Strategy,
    IReadOnlyList<RecommendedItem> Items);

public sealed record RecommendedItem(string ItemId, double Score, int Rank);

/// <summary>GeneratorStage result: per-user top-N + global popularity list.</summary>
public sealed class GeneratedRecommendations
{
    public required IReadOnlyList<GeneratedUserRecommendations> ByUser { get; init; }
    public required IReadOnlyList<RecommendedItem> Popular { get; init; }
}
