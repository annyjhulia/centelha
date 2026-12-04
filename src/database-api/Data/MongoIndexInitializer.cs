namespace DatabaseApi.Data;

public sealed class MongoIndexInitializer(
    MongoContext mongo,
    ILogger<MongoIndexInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var indexes = InteractionIndexDefinitions.Create();

        try
        {
            await mongo.Interactions.Indexes.CreateManyAsync(indexes, cancellationToken);

            logger.LogInformation(
                "MongoDB indexes ensured for interactions collection: {IndexNames}",
                string.Join(", ", indexes.Select(index => index.Options.Name)));
        }
        catch (Exception exception)
        {
            // Does not bring the database-api down if MongoDB is unavailable at startup:
            // the Postgres-based endpoints keep working and the indexes
            // will be ensured on the next startup.
            logger.LogError(
                exception,
                "Failed to ensure MongoDB indexes for the interactions collection; the API keeps initializing.");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
