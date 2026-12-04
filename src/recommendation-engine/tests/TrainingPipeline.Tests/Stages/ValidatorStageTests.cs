using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;
using TrainingPipeline.Stages;
using Xunit;

namespace TrainingPipeline.Tests.Stages;

public class ValidatorStageTests
{
    /// <summary>
    /// Dataset onde A e B sempre co-ocorrem em u1 e u2. No holdout removemos B do u1
    /// e B do u2; o modelo deveria recomendar B para u1 a partir de A (e idem para u2).
    /// This produces hits in Recall@K and shows the metric is non-trivial.
    /// </summary>
    private static (FeatureMatrix matrix, TrainedModel model) MakeFixture()
    {
        var trainCells = new List<FeatureCell>
        {
            new("u1", "A", 1.0),  // u1 só viu A (B foi pro holdout)
            new("u2", "A", 1.0),  // u2 só viu A (B foi pro holdout)
            new("u3", "A", 1.0),
            new("u3", "B", 1.0),  // sem u3 no train, B não teria vetor
        };
        var testCells = new List<FeatureCell>
        {
            new("u1", "B", 1.0),
            new("u2", "B", 1.0),
        };

        var matrix = new FeatureMatrix
        {
            Train = trainCells,
            Test = testCells,
            UserCount = 3,
            ItemCount = 2,
            Sparsity = 0.5
        };

        var itemVectors = trainCells
            .GroupBy(c => c.ItemId)
            .ToDictionary(g => g.Key,
                g => g.GroupBy(c => c.UserId).ToDictionary(x => x.Key, x => x.First().Rating));
        var userConsumption = trainCells
            .GroupBy(c => c.UserId)
            .ToDictionary(g => g.Key,
                g => g.GroupBy(c => c.ItemId).ToDictionary(x => x.Key, x => x.First().Rating));

        var model = new TrainedModel
        {
            ItemVectors = itemVectors,
            UserConsumption = userConsumption
        };
        return (matrix, model);
    }

    [Fact]
    public void Evaluate_CalculaRecallAndCoverageCoerentes()
    {
        var (matrix, model) = MakeFixture();
        var metrics = ValidatorStage.Evaluate(matrix, model, topN: 10, knnK: 20);

        metrics.EvaluatedUsers.Should().Be(2);  // u1 e u2 têm holdout + treino
        metrics.RecallAtK.Should().Be(1.0);     // ambos receberam B → recall perfeito
        metrics.PrecisionAtK.Should().BeApproximately(0.1, 1e-6);  // 1 hit em 10 recs
        metrics.Coverage.Should().BeGreaterThan(0);
        metrics.K.Should().Be(10);
    }

    [Fact]
    public async Task ExecuteAsync_QualityGate_ApprovesWhenMetricsPass()
    {
        var (matrix, model) = MakeFixture();
        var options = new PipelineOptions
        {
            QualityGate = new QualityGateOptions { MinRecallAt10 = 0.5, MinCoverage = 0.5, MaxRecallRegression = 1.0 },
            Baseline = new BaselineOptions { RecallAt10 = 0.5 }
        };
        var context = new PipelineContext
        {
            RunId = "t1", Logger = NullLogger.Instance,
            FeatureMatrix = matrix, Model = model
        };

        await new ValidatorStage(Options.Create(options)).ExecuteAsync(context, CancellationToken.None);

        context.Validation!.GatePassed.Should().BeTrue();
        context.Validation.GateFailures.Should().BeEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_QualityGate_FailsWhenRecallBelowThreshold()
    {
        var (matrix, model) = MakeFixture();
        // Fixture recall = 1.0; threshold > 1.0 guarantees rejection.
        var options = new PipelineOptions
        {
            QualityGate = new QualityGateOptions { MinRecallAt10 = 1.01, MinCoverage = 0.5, MaxRecallRegression = 1.0 },
            Baseline = new BaselineOptions { RecallAt10 = 0.5 }
        };
        var context = new PipelineContext
        {
            RunId = "t2", Logger = NullLogger.Instance,
            FeatureMatrix = matrix, Model = model
        };

        await new ValidatorStage(Options.Create(options)).ExecuteAsync(context, CancellationToken.None);

        context.Validation!.GatePassed.Should().BeFalse();
        context.Validation.GateFailures.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_QualityGate_FailsOnRegressionVsBaseline()
    {
        var (matrix, model) = MakeFixture();
        // Expected recall=1.0; baseline=2.0 (impossible) with tolerance 0 → regression of 1.0 detected.
        var options = new PipelineOptions
        {
            QualityGate = new QualityGateOptions { MinRecallAt10 = 0, MinCoverage = 0, MaxRecallRegression = 0 },
            Baseline = new BaselineOptions { RecallAt10 = 2.0 }
        };
        var context = new PipelineContext
        {
            RunId = "t3", Logger = NullLogger.Instance,
            FeatureMatrix = matrix, Model = model
        };

        await new ValidatorStage(Options.Create(options)).ExecuteAsync(context, CancellationToken.None);

        context.Validation!.GatePassed.Should().BeFalse();
        context.Validation.GateFailures.Should().Contain(f => f.Contains("baseline"));
    }
}
