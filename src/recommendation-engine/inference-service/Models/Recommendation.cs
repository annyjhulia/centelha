namespace InferenceService.Models;

public record Recommendation(string ItemId, double Score, int Rank);
