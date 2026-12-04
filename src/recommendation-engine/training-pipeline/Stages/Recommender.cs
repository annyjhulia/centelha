using TrainingPipeline.Models;

namespace TrainingPipeline.Stages;

/// <summary>
/// Logic shared between Validator (computes top-N on the holdout) and Generator (final
/// top-N for the user). Centralizes the cosine similarity and the KNN to avoid
/// drift between validation and generation — a subtle divergence here would falsify the metrics.
/// </summary>
internal static class Recommender
{
    /// <summary>
    /// Item-based top-N for a user from their consumed items. Mirrors
    /// RecommendItemBased of the inference-service: for each consumed item, finds the
    /// top-K vizinhos por cosseno e acumula score = similaridade × rating_origem.
    /// </summary>
    internal static List<RecommendedItem> RecommendForUser(
        IReadOnlyDictionary<string, Dictionary<string, double>> itemVectors,
        IReadOnlyDictionary<string, double> consumed,
        int topN,
        int k)
    {
        if (consumed.Count == 0) return [];

        var scores = new Dictionary<string, double>();
        var consumedKeys = new HashSet<string>(consumed.Keys);

        foreach (var (consumedItemId, ratingUser) in consumed)
        {
            if (!itemVectors.TryGetValue(consumedItemId, out var consumedVector)) continue;

            var similarities = new List<(string ItemId, double Sim)>();
            foreach (var (candidateId, candidateVector) in itemVectors)
            {
                if (candidateId == consumedItemId) continue;
                if (consumedKeys.Contains(candidateId)) continue;

                var sim = CosineSimilarity(consumedVector, candidateVector);
                if (sim > 0) similarities.Add((candidateId, sim));
            }

            foreach (var (candidateId, sim) in similarities.OrderByDescending(s => s.Sim).Take(k))
                scores[candidateId] = scores.GetValueOrDefault(candidateId) + sim * ratingUser;
        }

        return scores
            .OrderByDescending(s => s.Value)
            .Take(topN)
            .Select((s, idx) => new RecommendedItem(s.Key, s.Value, idx + 1))
            .ToList();
    }

    /// <summary>
    /// Most frequent items in the training matrix, excluding those already consumed by the user.
    /// Cold-start fallback (Architecture §3, §5).
    /// </summary>
    internal static List<RecommendedItem> Popularity(
        IReadOnlyDictionary<string, Dictionary<string, double>> itemVectors,
        ISet<string> excludedItems,
        int topN) =>
        itemVectors
            .Where(kv => !excludedItems.Contains(kv.Key))
            .Select(kv => (ItemId: kv.Key, Count: (double)kv.Value.Count))
            .OrderByDescending(x => x.Count)
            .Take(topN)
            .Select((x, idx) => new RecommendedItem(x.ItemId, x.Count, idx + 1))
            .ToList();

    internal static double CosineSimilarity(
        IReadOnlyDictionary<string, double> a, IReadOnlyDictionary<string, double> b)
    {
        // For ~99% sparsity: iterates the smaller vector (most often 'a') and looks up
        // the key in the larger one. Standard cosine; missing keys contribute 0 implicitly.
        var (small, large) = a.Count <= b.Count ? (a, b) : (b, a);
        if (small.Count == 0 || large.Count == 0) return 0;

        double dot = 0, normA = 0, normB = 0;
        foreach (var (k, va) in small)
        {
            normA += va * va;
            if (large.TryGetValue(k, out var vb)) dot += va * vb;
        }
        foreach (var v in large.Values) normB += v * v;
        if (normA == 0 || normB == 0) return 0;

        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }
}
