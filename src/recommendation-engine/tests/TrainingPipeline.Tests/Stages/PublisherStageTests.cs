using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using TrainingPipeline.Clients;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;
using TrainingPipeline.Stages;
using Xunit;

namespace TrainingPipeline.Tests.Stages;

public class PublisherStageTests
{
    private readonly Mock<IDatabaseApiClient> _client = new();

    private PipelineContext MakeContext(bool gatePassed)
    {
        var matrix = new FeatureMatrix
        {
            Train = [new FeatureCell("u1", "A", 1.0)],
            Test = [],
            UserCount = 1, ItemCount = 1, Sparsity = 0
        };
        return new PipelineContext
        {
            RunId = "run_test", Logger = NullLogger.Instance,
            FeatureMatrix = matrix,
            Model = new TrainedModel
            {
                ItemVectors = new Dictionary<string, Dictionary<string, double>>(),
                UserConsumption = new Dictionary<string, Dictionary<string, double>>()
            },
            Validation = new ValidationResult
            {
                Metrics = new EvaluationMetrics(0.1, 0.3, 0.15, 0.8, EvaluatedUsers: 10, K: 10),
                GatePassed = gatePassed,
                GateFailures = gatePassed ? [] : new List<string> { "Recall@10 baixo" }
            },
            Recommendations = new GeneratedRecommendations
            {
                ByUser = [new GeneratedUserRecommendations("u1", "item-based", [new RecommendedItem("B", 0.9, 1)])],
                Popular = [new RecommendedItem("A", 100, 1)]
            }
        };
    }

    [Fact]
    public async Task ExecuteAsync_GatePassed_SavesRecsAndModelMetricsAsPromoted()
    {
        var ctx = MakeContext(gatePassed: true);
        var stage = new PublisherStage(_client.Object, Options.Create(new PipelineOptions()));

        await stage.ExecuteAsync(ctx, CancellationToken.None);

        _client.Verify(c => c.UpsertRecommendationsAsync(
            It.Is<IReadOnlyList<UpsertRecommendationsItem>>(docs =>
                docs.Count == 2 && docs.Any(d => d.UserId == "__popular__")),
            "run_test",
            It.IsAny<CancellationToken>()), Times.Once);

        _client.Verify(c => c.PostModelMetricsAsync(
            It.Is<ModelMetricsPayload>(p => p.Status == "promoted" && p.RunId == "run_test"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_GateRejected_DoesNotSaveRecommendationsAndOnlyRecordsMetricAsRejected()
    {
        var ctx = MakeContext(gatePassed: false);
        var stage = new PublisherStage(_client.Object, Options.Create(new PipelineOptions()));

        await stage.ExecuteAsync(ctx, CancellationToken.None);

        _client.Verify(c => c.UpsertRecommendationsAsync(
            It.IsAny<IReadOnlyList<UpsertRecommendationsItem>>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);

        _client.Verify(c => c.PostModelMetricsAsync(
            It.Is<ModelMetricsPayload>(p => p.Status == "rejected"),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
