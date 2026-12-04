using DatabaseApi.Models;
using MongoDB.Driver;

namespace DatabaseApi.Repositories;

public class InteractionRepository(IMongoCollection<Interaction> collection) : IInteractionRepository
{
    public async Task InsertAsync(Interaction interaction)
    {
        await collection.InsertOneAsync(interaction);
    }

    public async Task<IEnumerable<Interaction>> GetForExportAsync(DateTime? since, int limit)
    {
        var clampedLimit = Math.Clamp(limit, 1, 5000);

        var filter = since.HasValue
            ? Builders<Interaction>.Filter.Gte(x => x.CreatedAt, since.Value)
            : Builders<Interaction>.Filter.Empty;

        var options = new FindOptions<Interaction>
        {
            Sort = Builders<Interaction>.Sort.Ascending(x => x.CreatedAt),
            Limit = clampedLimit
        };

        using var cursor = await collection.FindAsync(filter, options);
        return await cursor.ToListAsync();
    }
}
