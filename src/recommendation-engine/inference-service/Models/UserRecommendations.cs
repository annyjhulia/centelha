namespace InferenceService.Models;

/// <summary>
/// Response of GET /recommendations/{userId} from the Database API. Mirrors the document
/// "recommendations" in MongoDB. The id is a string because users are pseudonymized
/// (format "u_xxxxxxxxxxxxxxxx") or, in test datasets, arbitrary numeric IDs.
/// </summary>
public sealed record UserRecommendations(
    string Id,
    string Strategy,
    string ModelVersion,
    IReadOnlyList<RecommendationItem> Items,
    DateTime GeneratedAt);

public sealed record RecommendationItem(string ItemId, double Score, int Rank);
