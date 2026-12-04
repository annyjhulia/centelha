using RecommendationService.Models;
using RecommendationService.Services;

namespace RecommendationService.Services;

public interface IRecommendationOrchestrator
{
    Task<RecommendationsApiResponse> GetAsync(
        string userId, int top, Coordinates? userLocation, double? proximityWeight,
        CancellationToken cancellationToken);

    /// <summary>Runs the pipeline TWICE (without geo and with geo) and returns the comparative metrics.</summary>
    Task<GeoComparisonResponse> CompareAsync(
        string userId, int top, Coordinates userLocation, double? proximityWeight,
        CancellationToken cancellationToken);
}
