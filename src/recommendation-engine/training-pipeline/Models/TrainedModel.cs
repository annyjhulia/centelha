namespace TrainingPipeline.Models;

/// <summary>
/// TrainerStage output: item↔user vectors of the training matrix + ratings aggregated
/// per user (consumption). The top-N inference only needs these two maps in memory.
/// </summary>
public sealed class TrainedModel
{
    /// <summary>For each item, the (userId → rating) vector — used in the cosine.</summary>
    public required IReadOnlyDictionary<string, Dictionary<string, double>> ItemVectors { get; init; }

    /// <summary>For each user, the items consumed in training and their rating.</summary>
    public required IReadOnlyDictionary<string, Dictionary<string, double>> UserConsumption { get; init; }
}
