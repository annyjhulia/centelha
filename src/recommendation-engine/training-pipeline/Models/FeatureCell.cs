namespace TrainingPipeline.Models;

/// <summary>
/// A cell of the user × item matrix after applying per-type weights + log1p (Architecture §3).
/// Rating is the value that feeds the cosine similarity.
/// </summary>
public sealed record FeatureCell(string UserId, string ItemId, double Rating);

/// <summary>FeatureBuilder result: matrix + pre-computed train/test split.</summary>
public sealed class FeatureMatrix
{
    public required IReadOnlyList<FeatureCell> Train { get; init; }
    public required IReadOnlyList<FeatureCell> Test { get; init; }
    public required int UserCount { get; init; }
    public required int ItemCount { get; init; }
    public required double Sparsity { get; init; }
}
