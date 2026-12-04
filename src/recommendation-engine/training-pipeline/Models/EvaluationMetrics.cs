namespace TrainingPipeline.Models;

/// <summary>
/// Metrics computed on the holdout — the same set the Python notebook records,
/// so the quality gate can compare against the baseline (src/models/metricas_knn.json).
/// </summary>
public sealed record EvaluationMetrics(
    double PrecisionAtK,
    double RecallAtK,
    double F1AtK,
    double Coverage,
    int EvaluatedUsers,
    int K);

/// <summary>Result of the validation stage: metrics + quality gate decision.</summary>
public sealed class ValidationResult
{
    public required EvaluationMetrics Metrics { get; init; }
    public required bool GatePassed { get; init; }
    public required IReadOnlyList<string> GateFailures { get; init; }
}
