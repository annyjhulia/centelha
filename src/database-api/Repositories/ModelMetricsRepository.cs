using DatabaseApi.Data;
using DatabaseApi.Models;

namespace DatabaseApi.Repositories;

public sealed class ModelMetricsRepository(MongoContext mongo) : IModelMetricsRepository
{
    public async Task InsertAsync(ModelMetric metric, CancellationToken cancellationToken) =>
        await mongo.ModelMetrics.InsertOneAsync(metric, cancellationToken: cancellationToken);
}
