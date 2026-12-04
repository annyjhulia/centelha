using DatabaseApi.Data;
using DatabaseApi.Models;
using DatabaseApi.Models.Dtos;
using MongoDB.Driver;

namespace DatabaseApi.Repositories;

public sealed class UserRecommendationsRepository(MongoContext mongo) : IUserRecommendationsRepository
{
    public async Task UpsertManyAsync(
        IReadOnlyList<UserRecommendationsPayload> documents, CancellationToken cancellationToken)
    {
        if (documents.Count == 0) return;

        var generatedAt = DateTime.UtcNow;

        // BulkWrite with ReplaceOne+IsUpsert: 1 round-trip instead of N. Keeps order
        // not important (IsOrdered=false) → the driver parallelizes.
        var writes = documents.Select(d =>
        {
            var entity = new UserRecommendations
            {
                Id = d.UserId,
                Strategy = d.Strategy,
                ModelVersion = d.ModelVersion,
                Items = d.Items.Select(i => new RecommendationItem
                {
                    ItemId = i.ItemId,
                    Score = i.Score,
                    Rank = i.Rank
                }).ToList(),
                GeneratedAt = generatedAt
            };

            return new ReplaceOneModel<UserRecommendations>(
                Builders<UserRecommendations>.Filter.Eq(r => r.Id, d.UserId),
                entity)
            {
                IsUpsert = true
            };
        }).Cast<WriteModel<UserRecommendations>>().ToList();

        await mongo.Recommendations.BulkWriteAsync(
            writes,
            new BulkWriteOptions { IsOrdered = false },
            cancellationToken);
    }

    public async Task<UserRecommendations?> GetByIdAsync(string id, CancellationToken cancellationToken)
    {
        return await mongo.Recommendations
            .Find(Builders<UserRecommendations>.Filter.Eq(r => r.Id, id))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
