using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using TrackingService.Models;

namespace TrackingService.Clients;

/// <summary>
/// Forwards the interaction to the Database API (POST /interactions). The Tracking Service
/// does NOT access MongoDB directly — all persistence goes through the Database API.
/// </summary>
public sealed class DatabaseApiClient(
    HttpClient httpClient,
    ILogger<DatabaseApiClient> logger) : IDatabaseApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public async Task PostInteractionAsync(InteractionDocument interaction, CancellationToken cancellationToken)
    {
        // BaseAddress vem do Program.cs (Services:DatabaseApiUrl). Concatena com "interactions".
        var targetUrl = new Uri(httpClient.BaseAddress!, "interactions");
        logger.LogDebug("POST {Url} (type={Type})", targetUrl, interaction.Type);

        var response = await httpClient.PostAsJsonAsync("interactions", interaction, JsonOptions, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            // Read the error body (truncated) to ease diagnosis — useful when the
            // the database-api responds 400 for a missing field, or 503 when Mongo is down.
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            if (errorBody.Length > 500) errorBody = errorBody[..500] + "...(truncado)";

            logger.LogError(
                "database-api respondeu {StatusCode}: {Body}",
                (int)response.StatusCode, errorBody);

            response.EnsureSuccessStatusCode();  // joga a HttpRequestException padrão
        }

        logger.LogDebug("database-api respondeu {StatusCode}", (int)response.StatusCode);
    }
}
