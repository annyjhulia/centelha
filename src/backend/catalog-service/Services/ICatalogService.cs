using CatalogService.Models;

namespace CatalogService.Services;

public interface ICatalogService
{
    Task<ShowsListResponse> GetShowsAsync(string? query, string? genre);
    Task<IEnumerable<ShowSummary>> GetUpcomingShowsAsync();
    Task<ShowDetail?> GetShowByIdAsync(Guid id);
}
