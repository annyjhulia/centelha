using System.Globalization;
using TrainingPipeline.Clients;

namespace TrainingPipeline.Seed;

/// <summary>
/// One-shot seed of the historical CSV into the Mongo "interactions" collection. The original CSV
/// (src/dataset/dataset_recomendacao.csv) tem colunas user_id, item_id, ranking — onde
/// ranking ≈ session count. Generates <c>ranking</c> documents with type="view" so
/// preservar a intensidade de interesse: o FeatureBuilder vai re-agregar e produzir
/// log1p(ranking × view_weight), mathematically compatible with the notebook baseline.
/// </summary>
public sealed class CsvSeeder
{
    private readonly IDatabaseApiClient _client;
    private const int MaxViewsPerCell = 50;  // teto pra não inflar volume com outliers

    public CsvSeeder(IDatabaseApiClient client)
    {
        _client = client;
    }

    public async Task<int> SeedAsync(string csvPath, CancellationToken cancellationToken)
    {
        if (!File.Exists(csvPath))
            throw new FileNotFoundException($"CSV not found: {csvPath}", csvPath);

        using var reader = new StreamReader(csvPath);
        var header = reader.ReadLine() ?? throw new InvalidDataException("CSV without header.");
        var cols = header.Split(',').Select(c => c.Trim()).ToList();

        int userIdx = cols.IndexOf("user_id");
        int itemIdx = cols.IndexOf("item_id");
        int rankIdx = cols.IndexOf("ranking");

        if (userIdx < 0 || itemIdx < 0 || rankIdx < 0)
            throw new InvalidDataException("CSV precisa de user_id, item_id, ranking.");

        var inserted = 0;
        // Timestamps spread over a 90-day window in the past, so the ingest falls within the window.
        var baseTime = DateTime.UtcNow.AddDays(-90);
        var rng = new Random(42);

        string? line;
        while ((line = await reader.ReadLineAsync(cancellationToken)) is not null)
        {
            var parts = line.Split(',');
            if (parts.Length <= rankIdx) continue;
            if (!int.TryParse(parts[rankIdx], NumberStyles.Integer, CultureInfo.InvariantCulture, out var ranking))
                continue;
            if (ranking <= 0) continue;

            var userId = parts[userIdx].Trim();
            var itemId = parts[itemIdx].Trim();
            if (userId.Length == 0 || itemId.Length == 0) continue;

            var count = Math.Min(ranking, MaxViewsPerCell);
            for (int n = 0; n < count; n++)
            {
                var ts = baseTime.AddMinutes(rng.Next(0, 90 * 24 * 60));
                await _client.PostInteractionAsync(userId, "view", ts, itemId, cancellationToken);
                inserted++;
            }
        }

        return inserted;
    }
}
