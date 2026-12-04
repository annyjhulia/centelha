using DatabaseApi.Models;

namespace DatabaseApi.Repositories;

public interface IModelMetricsRepository
{
    /// <summary>Inserts the run record (immutable). Throws on duplicate _id.</summary>
    Task InsertAsync(ModelMetric metric, CancellationToken cancellationToken);
}
