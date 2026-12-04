using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace DatabaseApi.Models;

/// <summary>
/// Document of the "model_metrics" collection (RNF11): 1 doc per pipeline run,
/// recording metrics and the quality gate decision. Immutable — the pipeline only inserts,
/// never updates, which gives full historical traceability per run.
/// </summary>
public class ModelMetric
{
    /// <summary>Id do run (ex.: "run_2026-06-07_0300").</summary>
    [BsonId]
    public required string Id { get; set; }

    [BsonElement("model")]
    public required string Model { get; set; }

    /// <summary>Model parameters (K, topN, weighting). BsonDocument keeps the schema open.</summary>
    [BsonElement("params")]
    public BsonDocument? Params { get; set; }

    [BsonElement("metrics")]
    public BsonDocument? Metrics { get; set; }

    [BsonElement("datasetStats")]
    public BsonDocument? DatasetStats { get; set; }

    [BsonElement("gate")]
    public BsonDocument? Gate { get; set; }

    /// <summary>"promoted" quando o quality gate passa; "rejected" quando reprovou.</summary>
    [BsonElement("status")]
    public required string Status { get; set; }

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
