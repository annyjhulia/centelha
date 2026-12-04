using CatalogService.Models;
using CatalogService.Clients;

namespace CatalogService.Services;

public sealed class CatalogService : ICatalogService
{
    private const string LegacyUnavailablePrice = "Consulte a ticketeira";

    private readonly IDatabaseApiClient _databaseApiClient;

    public CatalogService(IDatabaseApiClient databaseApiClient)
    {
        _databaseApiClient = databaseApiClient;
    }

    public async Task<ShowsListResponse> GetShowsAsync(string? query, string? genre)
    {
        var result = await _databaseApiClient.GetShowsAsync(new ShowsQueryParams
        {
            Title = query,
            Genre = genre,
            Page = 1,
            PageSize = 100
        });

        return new ShowsListResponse(
            result.Data.Select(ToLegacySummary),
            result.Pagination.TotalItems
        );
    }

    public async Task<IEnumerable<ShowSummary>> GetUpcomingShowsAsync()
    {
        var result = await _databaseApiClient.GetUpcomingShowsAsync(new ShowsQueryParams
        {
            Page = 1,
            PageSize = 20
        });

        return result.Data.Select(ToLegacySummary);
    }

    public async Task<ShowDetail?> GetShowByIdAsync(Guid id)
    {
        var show = await _databaseApiClient.GetShowByIdAsync(id);
        return show is null ? null : ToLegacyDetail(show);
    }

    private static ShowSummary ToLegacySummary(ShowResponse show) =>
        new(
            show.Id,
            show.Title,
            FirstGenre(show.Genres),
            show.RatingAverage ?? 0,
            LegacyUnavailablePrice
        );

    private static ShowDetail ToLegacyDetail(ShowDetailResponse show) =>
        new(
            show.Id,
            show.Title,
            FirstGenre(show.Genres),
            show.Description,
            show.RatingAverage ?? 0,
            show.RatingCount,
            show.StartDate,
            show.EndDate,
            show.Venues.FirstOrDefault()?.Name,
            LegacyUnavailablePrice
        );

    private static string FirstGenre(IEnumerable<string> genres) =>
        genres.FirstOrDefault(g => !string.IsNullOrWhiteSpace(g)) ?? "Outros";
}
