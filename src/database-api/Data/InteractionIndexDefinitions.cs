using DatabaseApi.Models;
using MongoDB.Driver;

namespace DatabaseApi.Data;

public static class InteractionIndexDefinitions
{
    public const string UserCreatedAtIndexName = "idx_interactions_user_created_at";
    public const string TypeCreatedAtIndexName = "idx_interactions_type_created_at";
    public const string EventTypeIndexName = "idx_interactions_event_type";
    public const string CreatedAtTtlIndexName = "idx_interactions_created_at_ttl";
    public static readonly TimeSpan InteractionRetention = TimeSpan.FromDays(180);

    public static IReadOnlyList<CreateIndexModel<Interaction>> Create()
    {
        var keys = Builders<Interaction>.IndexKeys;

        return
        [
            new CreateIndexModel<Interaction>(
                keys.Ascending(x => x.UserId).Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = UserCreatedAtIndexName }),

            new CreateIndexModel<Interaction>(
                keys.Ascending(x => x.Type).Descending(x => x.CreatedAt),
                new CreateIndexOptions { Name = TypeCreatedAtIndexName }),

            new CreateIndexModel<Interaction>(
                keys.Ascending(x => x.EventId).Ascending(x => x.Type),
                new CreateIndexOptions<Interaction>
                {
                    Name = EventTypeIndexName,
                    PartialFilterExpression = Builders<Interaction>.Filter.Exists(x => x.EventId, true)
                }),

            new CreateIndexModel<Interaction>(
                keys.Ascending(x => x.CreatedAt),
                new CreateIndexOptions
                {
                    Name = CreatedAtTtlIndexName,
                    ExpireAfter = InteractionRetention
                })
        ];
    }
}
