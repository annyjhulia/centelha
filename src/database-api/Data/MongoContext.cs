using DatabaseApi.Models;
using MongoDB.Driver;

namespace DatabaseApi.Data;

/// <summary>
/// Wrapper over IMongoClient that exposes the typed collections of the aventura app.
/// The driver creates the collections on the first insert — no migration needed.
/// </summary>
public class MongoContext
{
    public IMongoDatabase Database { get; }

    /// <summary>Behavioral interaction log (append-only).</summary>
    public IMongoCollection<Interaction> Interactions =>
        Database.GetCollection<Interaction>("interactions");

    /// <summary>Pre-computed top-N per user (served by O(1) lookup). _id = userId.</summary>
    public IMongoCollection<UserRecommendations> Recommendations =>
        Database.GetCollection<UserRecommendations>("recommendations");

    /// <summary>Metrics + quality gate decision per run (1 doc per run).</summary>
    public IMongoCollection<ModelMetric> ModelMetrics =>
        Database.GetCollection<ModelMetric>("model_metrics");

    public MongoContext(IMongoClient client, IConfiguration config)
    {
        var dbName = config["MONGO_DATABASE_NAME"] ?? "aventura";
        Database = client.GetDatabase(dbName);
    }
}
