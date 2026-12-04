using InferenceService.Models;

namespace InferenceService.Repositories;

public interface IRecommendationsRepository
{
    /// <summary>O(1) lookup of the user top-N. Null = no document.</summary>
    Task<UserRecommendations?> GetByUserIdAsync(string userId, CancellationToken cancellationToken);

    /// <summary>Lookup of the global popularity doc (_id = "__popular__"). Cold-start.</summary>
    Task<UserRecommendations?> GetPopularAsync(CancellationToken cancellationToken);
}
