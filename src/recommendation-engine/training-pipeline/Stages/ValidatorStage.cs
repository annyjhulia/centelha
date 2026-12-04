using Microsoft.Extensions.Options;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;

namespace TrainingPipeline.Stages;

/// <summary>
/// 04 — avalia o modelo treinado no holdout e aplica o quality gate.
///
/// Metrics: Precision@K, Recall@K, F1@K, Coverage. K here is the recommendation TOP-N
/// (Recall@10 etc, as in the notebook), NOT the K neighbors of the KNN.
///
/// Quality gate (Arquitetura §5):
///   Recall@K ≥ MinRecallAtK  E  Coverage ≥ MinCoverage
///   E  Recall@K ≥ (baselineRecall − MaxRecallRegression)
///
/// If it fails, the model is discarded and the previous one keeps serving.
/// </summary>
public sealed class ValidatorStage : IPipelineStage
{
    public string Name => "04-Validator";

    private readonly PipelineOptions _options;

    public ValidatorStage(IOptions<PipelineOptions> options)
    {
        _options = options.Value;
    }

    public Task ExecuteAsync(PipelineContext context, CancellationToken cancellationToken)
    {
        var matrix = context.FeatureMatrix
            ?? throw new InvalidOperationException($"{Name} exige FeatureMatrix.");
        var model = context.Model
            ?? throw new InvalidOperationException($"{Name} exige Model.");

        var metrics = Evaluate(matrix, model, _options.TopN, _options.K);

        var failures = new List<string>();
        if (metrics.RecallAtK < _options.QualityGate.MinRecallAt10)
            failures.Add($"Recall@{metrics.K}={metrics.RecallAtK:F4} < min={_options.QualityGate.MinRecallAt10}");
        if (metrics.Coverage < _options.QualityGate.MinCoverage)
            failures.Add($"Coverage={metrics.Coverage:F4} < min={_options.QualityGate.MinCoverage}");

        var regressionFloor = _options.Baseline.RecallAt10 - _options.QualityGate.MaxRecallRegression;
        if (metrics.RecallAtK < regressionFloor)
            failures.Add($"Recall@{metrics.K}={metrics.RecallAtK:F4} < baseline−tolerance={regressionFloor:F4}");

        context.Validation = new ValidationResult
        {
            Metrics = metrics,
            GatePassed = failures.Count == 0,
            GateFailures = failures
        };

        context.Logger.LogInformation(
            "[{Stage}] P@{K}={P:F4} R@{K}={R:F4} F1@{K}={F1:F4} Coverage={Cov:F4} gate={Gate}",
            Name, metrics.K, metrics.PrecisionAtK, metrics.K, metrics.RecallAtK,
            metrics.K, metrics.F1AtK, metrics.Coverage, failures.Count == 0 ? "PASS" : "FAIL");
        if (failures.Count > 0)
            context.Logger.LogWarning("[{Stage}] gate failures: {Failures}", Name, string.Join("; ", failures));

        return Task.CompletedTask;
    }

    /// <summary>
    /// For each holdout user (who has items in test and some history in train),
    /// generates the top-N from the model and computes precision/recall against the test items.
    /// Coverage = fraction of distinct catalog items that appeared in any top-N.
    /// </summary>
    internal static EvaluationMetrics Evaluate(
        FeatureMatrix matrix, TrainedModel model, int topN, int knnK)
    {
        var testByUser = matrix.Test
            .GroupBy(c => c.UserId)
            .ToDictionary(g => g.Key, g => new HashSet<string>(g.Select(c => c.ItemId)));

        double sumPrecision = 0;
        double sumRecall = 0;
        int evaluated = 0;
        var recommendedItems = new HashSet<string>();

        foreach (var (userId, heldOut) in testByUser)
        {
            if (!model.UserConsumption.TryGetValue(userId, out var consumed)) continue;
            if (consumed.Count == 0 || heldOut.Count == 0) continue;

            var recs = Recommender.RecommendForUser(model.ItemVectors, consumed, topN, knnK);
            if (recs.Count == 0) continue;

            var hits = recs.Count(r => heldOut.Contains(r.ItemId));
            sumPrecision += (double)hits / topN;
            sumRecall += (double)hits / heldOut.Count;
            evaluated++;

            foreach (var r in recs) recommendedItems.Add(r.ItemId);
        }

        var precision = evaluated == 0 ? 0 : sumPrecision / evaluated;
        var recall = evaluated == 0 ? 0 : sumRecall / evaluated;
        var f1 = (precision + recall) == 0 ? 0 : 2 * precision * recall / (precision + recall);
        var coverage = matrix.ItemCount == 0 ? 0 : (double)recommendedItems.Count / matrix.ItemCount;

        return new EvaluationMetrics(precision, recall, f1, coverage, evaluated, topN);
    }
}
