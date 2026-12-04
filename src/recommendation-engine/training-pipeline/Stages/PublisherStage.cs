using Microsoft.Extensions.Options;
using TrainingPipeline.Clients;
using TrainingPipeline.Configurations;
using TrainingPipeline.Models;

namespace TrainingPipeline.Stages;

/// <summary>
/// 06 — promotes the model if the quality gate passed. Otherwise, writes only the
/// model_metrics with status=rejected and keeps the last approved model serving
/// (RNF04/RNF05). Always persists the run record for auditing.
/// </summary>
public sealed class PublisherStage : IPipelineStage
{
    public string Name => "06-Publisher";

    private readonly IDatabaseApiClient _client;
    private readonly PipelineOptions _options;

    public PublisherStage(IDatabaseApiClient client, IOptions<PipelineOptions> options)
    {
        _client = client;
        _options = options.Value;
    }

    public async Task ExecuteAsync(PipelineContext context, CancellationToken cancellationToken)
    {
        var validation = context.Validation
            ?? throw new InvalidOperationException($"{Name} exige Validation.");
        var matrix = context.FeatureMatrix
            ?? throw new InvalidOperationException($"{Name} exige FeatureMatrix.");

        var status = validation.GatePassed ? "promoted" : "rejected";

        if (validation.GatePassed)
        {
            var recs = context.Recommendations
                ?? throw new InvalidOperationException("Validation passou mas Recommendations vazio.");

            var documents = recs.ByUser
                .Select(u => new UpsertRecommendationsItem(u.UserId, u.Strategy, u.Items))
                .ToList();

            // Global popularity doc: cold-start for users without a document of their own.
            documents.Add(new UpsertRecommendationsItem("__popular__", "popularity", recs.Popular));

            await _client.UpsertRecommendationsAsync(documents, context.RunId, cancellationToken);
            context.Logger.LogInformation(
                "[{Stage}] upsert recommendations: {Total} documentos (incl. __popular__)",
                Name, documents.Count);
        }
        else
        {
            context.Logger.LogWarning(
                "[{Stage}] gate REPROVOU — modelo descartado, recs anteriores preservadas", Name);
        }

        await _client.PostModelMetricsAsync(BuildMetricsPayload(context, matrix, validation, status), cancellationToken);
        context.Logger.LogInformation("[{Stage}] model_metrics gravado (status={Status})", Name, status);
    }

    private ModelMetricsPayload BuildMetricsPayload(
        PipelineContext context, FeatureMatrix matrix, ValidationResult validation, string status) =>
        new(
            RunId: context.RunId,
            Model: "Item-Based KNN",
            Status: status,
            Params: new
            {
                k = _options.K,
                topN = _options.TopN,
                weighting = "log1p",
                weights = new
                {
                    view = _options.Weights.View,
                    click = _options.Weights.Click,
                    favorite = _options.Weights.Favorite,
                    buyLink = _options.Weights.BuyLink,
                    dwellBase = _options.Weights.DwellBase,
                    dwellLogCap = _options.Weights.DwellLogCap
                }
            },
            Metrics: new
            {
                Precisao_at_10 = validation.Metrics.PrecisionAtK,
                Recall_at_10 = validation.Metrics.RecallAtK,
                F1_at_10 = validation.Metrics.F1AtK,
                Coverage = validation.Metrics.Coverage,
                evaluatedUsers = validation.Metrics.EvaluatedUsers
            },
            DatasetStats: new
            {
                users = matrix.UserCount,
                items = matrix.ItemCount,
                interactions = matrix.Train.Count + matrix.Test.Count,
                sparsity = matrix.Sparsity
            },
            Gate: new
            {
                passed = validation.GatePassed,
                failures = validation.GateFailures,
                thresholds = new
                {
                    Recall_at_10 = _options.QualityGate.MinRecallAt10,
                    Coverage = _options.QualityGate.MinCoverage,
                    maxRecallRegression = _options.QualityGate.MaxRecallRegression,
                    baselineRecall = _options.Baseline.RecallAt10
                }
            });
}
