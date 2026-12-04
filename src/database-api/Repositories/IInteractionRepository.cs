using DatabaseApi.Models;

namespace DatabaseApi.Repositories;

public interface IInteractionRepository
{
    Task InsertAsync(Interaction interaction);
    Task<IEnumerable<Interaction>> GetForExportAsync(DateTime? since, int limit);
}
