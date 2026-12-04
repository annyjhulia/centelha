using TrainingPipeline.Models;

namespace TrainingPipeline.Clients;

public interface IDatabaseApiClient
{
    Task<IReadOnlyList<RawInteraction>> GetInteractionsSinceAsync(
        DateTime? since, int limit, CancellationToken cancellationToken);

    Task PostInteractionAsync(
        string userId, string type, DateTime createdAt, string? eventId, CancellationToken cancellationToken);

    Task UpsertRecommendationsAsync(
        IReadOnlyList<UpsertRecommendationsItem> documents, string modelVersion, CancellationToken cancellationToken);

    Task PostModelMetricsAsync(
        ModelMetricsPayload payload, CancellationToken cancellationToken);
}

public sealed record UpsertRecommendationsItem(
    string UserId, string Strategy, IReadOnlyList<RecommendedItem> Items);

public sealed record ModelMetricsPayload(
    string RunId,
    string Model,
    string Status,
    object? Params,
    object? Metrics,
    object? DatasetStats,
    object? Gate);
