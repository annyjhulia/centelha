using CatalogService.Models;

namespace CatalogService.Clients;

public interface IDatabaseApiClient
{
    Task<PagedResult<ShowResponse>> GetShowsAsync(ShowsQueryParams query);
    Task<IReadOnlyCollection<VenueResponse>> GetAventuraVenuesAsync();
    Task<ShowResponse?> GetShowBySourceItemIdAsync(int sourceItemId);
    Task<ShowDetailResponse?> GetShowByIdAsync(Guid id);
    Task<PagedResult<ShowResponse>> GetUpcomingShowsAsync(ShowsQueryParams query);
}
