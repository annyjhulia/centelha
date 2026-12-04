using System.Net.Http.Json;
using System.Text.Json;
using RecommendationService.Models;

namespace RecommendationService.Clients;

public sealed class InferenceClient(HttpClient httpClient) : IInferenceClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<InferenceResponse> GetRecommendationsAsync(
        string userId, int top, CancellationToken cancellationToken)
    {
        var url = $"recommendations?userId={Uri.EscapeDataString(userId)}&top={top}";
        var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<InferenceResponse>(Json, cancellationToken);
        return payload ?? new InferenceResponse(userId, "popularity", 0, []);
    }
}
