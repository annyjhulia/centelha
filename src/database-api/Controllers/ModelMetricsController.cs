using DatabaseApi.Models;
using DatabaseApi.Models.Dtos;
using DatabaseApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using System.Text.Json;

namespace DatabaseApi.Controllers;

/// <summary>
/// POST /model-metrics — written by the PublisherStage at the end of each run. Immutable:
/// se o mesmo runId chega duas vezes, o segundo insert falha (DuplicateKey) — o
/// the pipeline must generate a unique runId per run.
/// </summary>
[ApiController]
[Route("model-metrics")]
[Produces("application/json")]
public sealed class ModelMetricsController(IModelMetricsRepository repository) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateModelMetricRequest request, CancellationToken cancellationToken)
    {
        if (request is null
            || string.IsNullOrWhiteSpace(request.RunId)
            || string.IsNullOrWhiteSpace(request.Model)
            || string.IsNullOrWhiteSpace(request.Status))
        {
            return BadRequest(new { message = "Fields 'runId', 'model' and 'status' are required." });
        }

        var doc = new ModelMetric
        {
            Id = request.RunId,
            Model = request.Model,
            Status = request.Status,
            Params = ToBsonDocument(request.Params),
            Metrics = ToBsonDocument(request.Metrics),
            DatasetStats = ToBsonDocument(request.DatasetStats),
            Gate = ToBsonDocument(request.Gate),
            CreatedAt = DateTime.UtcNow
        };

        await repository.InsertAsync(doc, cancellationToken);
        return Created($"/model-metrics/{doc.Id}", new { id = doc.Id });
    }

    private static BsonDocument? ToBsonDocument(JsonElement? element)
    {
        if (element is null || element.Value.ValueKind == JsonValueKind.Undefined) return null;
        var json = element.Value.GetRawText();
        return string.IsNullOrWhiteSpace(json) ? null : BsonSerializer.Deserialize<BsonDocument>(json);
    }
}
