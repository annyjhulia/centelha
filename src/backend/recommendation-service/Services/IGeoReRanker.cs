using RecommendationService.Models;

namespace RecommendationService.Services;

public interface IGeoReRanker
{
    /// <summary>
    /// Re-ranks the KNN top-N combining the original score and proximity to the user.
    /// Items without known coordinates keep only the KNN part (they are not penalized
    /// nor excluded — Architecture §4: "without fully excluding relevant distant items").
    /// </summary>
    IReadOnlyList<RankedItem> ReRank(
        IReadOnlyList<InferenceRecommendation> items,
        IReadOnlyDictionary<string, VenueLocation> venues,
        Coordinates? userLocation,
        double proximityWeight);
}

public sealed record RankedItem(
    string ItemId,
    int Rank,
    double FinalScore,
    double ScoreKnn,
    double? ProximityScore,
    double? DistanceKm,
    string? Venue);
