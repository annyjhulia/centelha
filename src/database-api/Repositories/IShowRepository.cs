using DatabaseApi.Models.Dtos;

namespace DatabaseApi.Repositories;

public interface IShowRepository
{
    Task<PagedResult<ShowDto>> GetShowsAsync(ShowFilter filter);
    Task<ShowDto?> GetShowBySourceItemIdAsync(int sourceItemId);
    Task<ShowDetailDto?> GetShowByIdAsync(Guid id);
    Task<PagedResult<ShowDto>> GetUpcomingShowsAsync(ShowFilter filter);
}
