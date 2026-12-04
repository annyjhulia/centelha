using Microsoft.Extensions.Options;
using TrainingPipeline.Clients;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;

namespace TrainingPipeline.Stages;

/// <summary>
/// 01 — reads interactions from the "interactions" collection via the Database API. Window defined in
/// IngestSinceDays (default 180); IngestLimit protects the run memory.
/// </summary>
public sealed class IngestStage : IPipelineStage
{
    public string Name => "01-Ingest";

    private readonly IDatabaseApiClient _client;
    private readonly PipelineOptions _options;

    public IngestStage(IDatabaseApiClient client, IOptions<PipelineOptions> options)
    {
        _client = client;
        _options = options.Value;
    }

    public async Task ExecuteAsync(PipelineContext context, CancellationToken cancellationToken)
    {
        var since = _options.IngestSinceDays > 0
            ? DateTime.UtcNow.AddDays(-_options.IngestSinceDays)
            : (DateTime?)null;

        var interactions = await _client.GetInteractionsSinceAsync(since, _options.IngestLimit, cancellationToken);
        context.Interactions = interactions;

        context.Logger.LogInformation(
            "[{Stage}] {Count} interactions loaded (since={Since})", Name, interactions.Count, since);
    }
}
