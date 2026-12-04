using Microsoft.Extensions.Options;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;

namespace TrainingPipeline.Stages;

/// <summary>
/// 03 — ports the logic of RecommendationService.cs (inference-service) to the batch.
/// Builds the item→{user: rating} vectors over the TRAINING set. The cosine
/// similarity itself is deferred to the Generator/Validator (computing now all
/// item×item pairs explodes in catalogs with thousands of items, and most cells
/// are zero).
/// </summary>
public sealed class TrainerStage : IPipelineStage
{
    public string Name => "03-Trainer";

    private readonly PipelineOptions _options;

    public TrainerStage(IOptions<PipelineOptions> options)
    {
        _options = options.Value;
    }

    public Task ExecuteAsync(PipelineContext context, CancellationToken cancellationToken)
    {
        var matrix = context.FeatureMatrix
            ?? throw new InvalidOperationException($"{Name} exige FeatureMatrix populado.");

        var itemVectors = matrix.Train
            .GroupBy(c => c.ItemId)
            .ToDictionary(
                g => g.Key,
                g => g.GroupBy(c => c.UserId)
                      .ToDictionary(x => x.Key, x => x.Average(v => v.Rating)));

        var userConsumption = matrix.Train
            .GroupBy(c => c.UserId)
            .ToDictionary(
                g => g.Key,
                g => g.GroupBy(c => c.ItemId)
                      .ToDictionary(x => x.Key, x => x.Average(v => v.Rating)));

        context.Model = new TrainedModel
        {
            ItemVectors = itemVectors,
            UserConsumption = userConsumption
        };

        context.Logger.LogInformation(
            "[{Stage}] K={K} itemVectors={Items} users={Users}",
            Name, _options.K, itemVectors.Count, userConsumption.Count);

        return Task.CompletedTask;
    }
}
