using System.Text.Json.Serialization;

namespace DatabaseApi.Models.Dtos;

/// <summary>
/// Payload de POST /model-metrics. Os blocos "params", "metrics", "datasetStats" e "gate"
/// come as JsonElement (free schema) and are copied to a BsonDocument in the repository —
/// so the Validator can add/remove fields without touching the contract.
/// </summary>
public sealed class CreateModelMetricRequest
{
    public required string RunId { get; init; }
    public required string Model { get; init; }
    public required string Status { get; init; }

    [JsonPropertyName("params")]
    public System.Text.Json.JsonElement? Params { get; init; }

    [JsonPropertyName("metrics")]
    public System.Text.Json.JsonElement? Metrics { get; init; }

    [JsonPropertyName("datasetStats")]
    public System.Text.Json.JsonElement? DatasetStats { get; init; }

    [JsonPropertyName("gate")]
    public System.Text.Json.JsonElement? Gate { get; init; }
}
