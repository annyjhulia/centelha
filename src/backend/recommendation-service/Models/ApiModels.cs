namespace RecommendationService.Models;

// ─── Resposta da API ────────────────────────────────────────────────────────

public sealed record RecommendationsApiResponse(
    string UserId,
    string Strategy,
    int Count,
    bool GeoApplied,
    double ProximityWeight,
    IReadOnlyList<RecommendationItemDto> Items);

public sealed record RecommendationItemDto(
    string ItemId,
    int Rank,
    double Score,
    double ScoreKnn,
    double? ProximityScore,
    double? DistanceKm,
    string? Venue);

/// <summary>Response of the before/after comparison endpoint for geographic re-ranking.</summary>
public sealed record GeoComparisonResponse(
    string UserId,
    double ProximityWeight,
    GeoComparisonSide WithoutGeo,
    GeoComparisonSide WithGeo,
    GeoComparisonStats Stats);

public sealed record GeoComparisonSide(string Strategy, IReadOnlyList<RecommendationItemDto> Items);

public sealed record GeoComparisonStats(
    int OverlapAtK,
    double AverageDistanceKmBefore,
    double AverageDistanceKmAfter,
    int RankChanges);

// ─── Modelos internos (vindos do inference / catalog) ───────────────────────

public sealed record InferenceRecommendation(string ItemId, double Score, int Rank);

public sealed record InferenceResponse(
    string UserId, string Strategy, int Count, IReadOnlyList<InferenceRecommendation> Items);

public sealed record VenueLocation(string ItemId, string? VenueName, double? Latitude, double? Longitude);
