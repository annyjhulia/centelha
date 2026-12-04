using RecommendationService.Services;

namespace RecommendationService.Services;

public interface IDistanceCalculator
{
    /// <summary>Distance in kilometers between two points on the Earth surface.</summary>
    double DistanceKm(Coordinates a, Coordinates b);
}
