using DatabaseApi.Models;
using DatabaseApi.Models.Dtos;

namespace DatabaseApi.Repositories;

public interface IUserRecommendationsRepository
{
    /// <summary>
    /// Bulk upsert of the recommendation documents (1 per user, plus the global doc
    /// "__popular__"). Used by the PublisherStage at the end of each promoted run.
    /// </summary>
    Task UpsertManyAsync(
        IReadOnlyList<UserRecommendationsPayload> documents, CancellationToken cancellationToken);

    /// <summary>O(1) lookup used by inference. Returns null if the user has no doc yet.</summary>
    Task<UserRecommendations?> GetByIdAsync(string id, CancellationToken cancellationToken);
}
