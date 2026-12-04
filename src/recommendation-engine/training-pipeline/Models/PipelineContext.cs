using Microsoft.Extensions.Logging;

namespace TrainingPipeline.Models;

/// <summary>
/// "Carries" the state of a run through the stages. Each stage reads what it needs from the context
/// and writes what it produces. Keeps the orchestrator (Program.cs) simple — it just wires stages
/// in sequence. RunId is generated once at the start.
/// </summary>
public sealed class PipelineContext
{
    public required string RunId { get; init; }
    public required ILogger Logger { get; init; }

    public IReadOnlyList<RawInteraction>? Interactions { get; set; }
    public FeatureMatrix? FeatureMatrix { get; set; }
    public TrainedModel? Model { get; set; }
    public ValidationResult? Validation { get; set; }
    public GeneratedRecommendations? Recommendations { get; set; }
}
