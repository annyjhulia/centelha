using InferenceService.Models;

namespace InferenceService.Services;

public interface IRecommendationService
{
    Task<RecommendationsResponse> RecommendAsync(string userId, int top, CancellationToken cancellationToken);
}
