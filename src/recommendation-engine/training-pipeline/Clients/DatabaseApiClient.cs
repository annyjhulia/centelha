using System.Net.Http.Json;
using System.Text.Json;
using TrainingPipeline.Models;

namespace TrainingPipeline.Clients;

/// <summary>
/// HTTP client for the Database API. The training-pipeline does NOT access MongoDB
/// directly — all I/O goes through here, to stay consistent with the rule
/// "only the database-api talks to the database".
/// </summary>
public sealed class DatabaseApiClient(HttpClient httpClient) : IDatabaseApiClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyList<RawInteraction>> GetInteractionsSinceAsync(
        DateTime? since, int limit, CancellationToken cancellationToken)
    {
        var qs = $"interactions?limit={limit}";
        if (since.HasValue)
            qs += $"&since={Uri.EscapeDataString(since.Value.ToUniversalTime().ToString("o"))}";

        var response = await httpClient.GetAsync(qs, cancellationToken);
        response.EnsureSuccessStatusCode();

        var raw = await response.Content.ReadFromJsonAsync<List<RawInteraction>>(Json, cancellationToken);
        return raw ?? [];
    }

    public async Task PostInteractionAsync(
        string userId, string type, DateTime createdAt, string? eventId, CancellationToken cancellationToken)
    {
        var body = new
        {
            userId,
            type,
            eventId,
            createdAt = createdAt.ToUniversalTime()
        };

        var response = await httpClient.PostAsJsonAsync("interactions", body, Json, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpsertRecommendationsAsync(
        IReadOnlyList<UpsertRecommendationsItem> documents, string modelVersion, CancellationToken cancellationToken)
    {
        var body = new
        {
            documents = documents.Select(d => new
            {
                userId = d.UserId,
                strategy = d.Strategy,
                modelVersion,
                items = d.Items
            })
        };

        var response = await httpClient.PostAsJsonAsync("recommendations/bulk", body, Json, cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    public async Task PostModelMetricsAsync(
        ModelMetricsPayload payload, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync("model-metrics", payload, Json, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
