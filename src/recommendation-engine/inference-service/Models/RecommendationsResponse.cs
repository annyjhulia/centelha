namespace InferenceService.Models;

/// <summary>Inference API response (GET /recommendations).</summary>
public sealed record RecommendationsResponse(
    string UserId,
    string Strategy,
    int Count,
    IReadOnlyList<Recommendation> Items);
