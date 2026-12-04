using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using InferenceService.Models;

namespace InferenceService.Repositories;

/// <summary>
/// Repository that serves the pre-computed recommendations via the Database API. Keeps the
/// principle "only the database-api talks to the database" — the inference-service never opens
/// a direct connection to Mongo.
/// </summary>
public sealed class DatabaseApiRecommendationsRepository : IRecommendationsRepository
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private const string PopularDocId = "__popular__";

    private readonly HttpClient _httpClient;

    public DatabaseApiRecommendationsRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<UserRecommendations?> GetByUserIdAsync(string userId, CancellationToken cancellationToken) =>
        FetchAsync(userId, cancellationToken);

    public Task<UserRecommendations?> GetPopularAsync(CancellationToken cancellationToken) =>
        FetchAsync(PopularDocId, cancellationToken);

    private async Task<UserRecommendations?> FetchAsync(string id, CancellationToken cancellationToken)
    {
        var encoded = Uri.EscapeDataString(id);
        using var response = await _httpClient.GetAsync($"recommendations/{encoded}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserRecommendations>(Json, cancellationToken);
    }
}
