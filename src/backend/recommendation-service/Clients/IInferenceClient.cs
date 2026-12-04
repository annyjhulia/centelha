using RecommendationService.Models;

namespace RecommendationService.Clients;

public interface IInferenceClient
{
    /// <summary>Fetches the user top-N from the inference-service (pre-computed lookup).</summary>
    Task<InferenceResponse> GetRecommendationsAsync(
        string userId, int top, CancellationToken cancellationToken);
}
