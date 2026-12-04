namespace TrainingPipeline.Configurations;

/// <summary>
/// training-pipeline configuration. Bound to the "Pipeline" section of appsettings.json
/// so that all hyperparameters (weights, K, quality gate) are tunable without
/// recompilar.
/// </summary>
public sealed class PipelineOptions
{
    public int TopN { get; init; } = 10;
    public int K { get; init; } = 20;
    public double TestSplitRatio { get; init; } = 0.3;
    public int RandomSeed { get; init; } = 42;
    public int IngestSinceDays { get; init; } = 180;
    public int IngestLimit { get; init; } = 1_000_000;

    public WeightOptions Weights { get; init; } = new();
    public QualityGateOptions QualityGate { get; init; } = new();
    public BaselineOptions Baseline { get; init; } = new();
}

/// <summary>
/// Weights per event type (Architecture §3). DwellBase + min(log1p(dur/1000), DwellLogCap)
/// is the final dwell weight.
/// </summary>
public sealed class WeightOptions
{
    public double View { get; init; } = 1.0;
    public double Click { get; init; } = 2.0;
    public double DwellBase { get; init; } = 1.0;
    public double DwellLogCap { get; init; } = 3.0;
    public double Favorite { get; init; } = 4.0;
    public double BuyLink { get; init; } = 5.0;
}

/// <summary>Limiares do quality gate (Arquitetura §5).</summary>
public sealed class QualityGateOptions
{
    public double MinRecallAt10 { get; init; } = 0.25;
    public double MinCoverage { get; init; } = 0.60;
    public double MaxRecallRegression { get; init; } = 0.02;
}

/// <summary>Reference metrics of the previous model (for comparison in the gate).</summary>
public sealed class BaselineOptions
{
    public double RecallAt10 { get; init; } = 0.2886;
}
